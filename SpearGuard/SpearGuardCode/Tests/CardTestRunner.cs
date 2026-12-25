using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using MegaCrit.Sts2.Core.AutoSlay;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.CardRewardAlternatives;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Multiplayer;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.TestSupport;
using MegaCrit.Sts2.Core.Unlocks;

namespace SpearGuard.Code.Tests;

[AttributeUsage(AttributeTargets.Method)]
public sealed class CardTestAttribute(Type? characterType = null, Type? encounterType = null, int playerCount = 1) : Attribute
{
    public Type? CharacterType { get; } = characterType;
    public Type? EncounterType { get; } = encounterType;
    public int PlayerCount { get; } = playerCount;
}

public sealed record CardTestCase(string Name, Func<TestContext, Task> Run);

public sealed record TestFailure(string Name, string Message, string Details);

public sealed record TestRunResult(
    string Seed,
    TimeSpan Duration,
    IReadOnlyList<string> Passed,
    IReadOnlyList<TestFailure> Failed)
{
    [JsonIgnore] public bool Success => Failed.Count == 0;

    public void WriteJson(string path)
    {
        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, json);
    }
}

public static class Assert
{
    public static void IsTrue(bool condition, string message = "Assertion failed.")
    {
        if (!condition) throw new Exception($"[Assert] {message}");
    }

    public static void AreEqual<T>(T expected, T actual, string message = "")
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new Exception($"[Assert] Expected {expected} but got {actual}. {message}");
    }
}

public sealed class TestContext(CombatState combat, IReadOnlyList<Player> players)
{
    public CombatState Combat { get; } = combat;
    public Player Player { get; } = players[0];
    public IReadOnlyList<Player> Players { get; } = players;

    public Task<CardModel> AddCardToHand<T>() where T : CardModel => AddCardToHand<T>(Player);

    public async Task<CardModel> AddCardToHand<T>(Player player) where T : CardModel
    {
        var card = Combat.CreateCard(ModelDb.Card<T>(), player);
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, player);
        return card;
    }

    public async Task<CardModel> AddCardToDiscard<T>(Player? player = null) where T : CardModel
    {
        player ??= Player;
        var card = Combat.CreateCard(ModelDb.Card<T>(), player);
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Discard, player);
        return card;
    }

    public async Task PlayCard(CardModel card, Creature? target = null)
    {
        await CardCmd.AutoPlay(new BlockingPlayerChoiceContext(), card, target);
    }

    public async Task PlayCardManually(CardModel card, Creature? target = null)
    {
        var cost = card.EnergyCost.CostsX
            ? Player.PlayerCombatState?.Energy ?? 0
            : Math.Max(0, card.EnergyCost.GetWithModifiers(CostModifiers.All));

        await card.OnPlayWrapper(
            new BlockingPlayerChoiceContext(),
            target,
            isAutoPlay: false,
            new ResourceInfo
            {
                EnergySpent = cost,
                EnergyValue = cost,
                StarsSpent = 0,
                StarValue = 0
            });
    }

    public async Task ClearHand(Player? player = null)
    {
        player ??= Player;
        var hand = PileType.Hand.GetPile(player).Cards.ToList();
        if (hand.Count > 0) await CardPileCmd.Add(hand, PileType.Discard);
    }

    public async Task AdvanceToNextPlayerTurn()
    {
        PlayerCmd.EndTurn(Player, false);
        var targetTurn = (Player.PlayerCombatState?.TurnNumber ?? 1) + 1;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        while (!CombatManager.Instance.IsOverOrEnding
               && sw.Elapsed < TimeSpan.FromSeconds(10)
               && (Player.PlayerCombatState?.TurnNumber ?? 0) < targetTurn
               && Player.PlayerCombatState?.Phase != PlayerTurnPhase.Play)
        {
            await Task.Yield();
        }
        while (!CombatManager.Instance.IsOverOrEnding
               && sw.Elapsed < TimeSpan.FromSeconds(10)
               && Player.PlayerCombatState?.Phase != PlayerTurnPhase.Play)
        {
            await Task.Yield();
        }
    }
}

public sealed class CardTestRunner
{
    private readonly List<(string testName, Exception ex)> _failures = [];
    private readonly List<string> _passed = [];
    private RunState _run = null!;

    public async Task<TestRunResult> RunAllTestsAsync(string seed, CancellationToken ct, string? filter = null)
    {
        var started = DateTime.UtcNow;
        var wasTestMode = TestMode.IsOn;
        TestMode.IsOn = true;
        var selectorScope = CardSelectorStack.SetTestSelector(new FirstCardSelector());

        try
        {
            var testMethods = typeof(CardTestRunner).Assembly
                .GetTypes()
                .SelectMany(t => t.GetMethods())
                .Where(m => m.GetCustomAttributes(typeof(CardTestAttribute), false).Length > 0)
                .Where(m => string.IsNullOrEmpty(filter) ||
                            $"{m.DeclaringType?.Name}.{m.Name}".Contains(filter, StringComparison.OrdinalIgnoreCase))
                .OrderBy(m => typeof(Task).IsAssignableFrom(m.ReturnType) ? 0 : 1)
                .ThenBy(m => m.DeclaringType?.Name)
                .ThenBy(m => m.Name)
                .ToList();

            AutoSlayLog.Action($"[SpearGuardTest] Found {testMethods.Count} test methods" +
                               (string.IsNullOrEmpty(filter) ? "." : $" matching '{filter}'."));

            foreach (var method in testMethods)
            {
                ct.ThrowIfCancellationRequested();
                var testName = $"{method.DeclaringType?.Name}.{method.Name}";
                var attr = (CardTestAttribute)method.GetCustomAttributes(typeof(CardTestAttribute), false).First();

                try
                {
                    if (typeof(Task).IsAssignableFrom(method.ReturnType))
                    {
                        await RunSingleTest(method, testName, seed, attr);
                        _passed.Add(testName);
                    }
                    else if (typeof(IEnumerable<CardTestCase>).IsAssignableFrom(method.ReturnType))
                    {
                        await RunPoolTest(method, testName, seed, attr, ct);
                    }
                    else
                    {
                        throw new InvalidOperationException(
                            $"{testName} must return Task or IEnumerable<CardTestCase>, got {method.ReturnType.Name}.");
                    }
                }
                catch (Exception ex)
                {
                    var actualEx = ex.InnerException ?? ex;
                    _failures.Add((testName, actualEx));
                    AutoSlayLog.Error($"[FAILED] {testName}: {actualEx.Message}");
                }
            }
        }
        finally
        {
            selectorScope.Dispose();
            TestMode.IsOn = wasTestMode;
            Report();
        }

        return new TestRunResult(seed, DateTime.UtcNow - started, _passed.ToList(),
            _failures.Select(f => new TestFailure(f.testName, f.ex.Message, f.ex.ToString())).ToList());
    }

    private async Task RunSingleTest(MethodInfo method, string testName, string seed, CardTestAttribute attr)
    {
        try
        {
            var (combat, players) = await NewCombatAsync(seed, attr);
            var context = new TestContext(combat, players);
            AutoSlayLog.Info($"Running: {testName}");
            var instance = Activator.CreateInstance(method.DeclaringType!);
            await (Task)method.Invoke(instance, [context])!;
        }
        finally
        {
            EndCombat();
        }
    }

    private async Task RunPoolTest(MethodInfo method, string testName, string seed, CardTestAttribute attr, CancellationToken ct)
    {
        AutoSlayLog.Info($"Running: {testName}");
        var characterType = attr.CharacterType ?? typeof(Ironclad);
        var characterModel = ModelDb.GetById<CharacterModel>(ModelDb.GetId(characterType));

        var instance = Activator.CreateInstance(method.DeclaringType!);
        var cases = (IEnumerable<CardTestCase>)method.Invoke(instance, [characterModel])!;

        foreach (var testCase in cases)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                var (combat, players) = await NewCombatAsync(seed, attr);
                var context = new TestContext(combat, players);
                await testCase.Run(context);
                _passed.Add($"{testName}:{testCase.Name}");
            }
            catch (Exception ex)
            {
                var actual = ex.InnerException ?? ex;
                _failures.Add(($"{testName}:{testCase.Name}", actual));
                AutoSlayLog.Error($"[FAILED] {testName}:{testCase.Name}: {actual.Message}");
            }
            finally
            {
                EndCombat();
            }
        }
    }

    private void Report()
    {
        if (_failures.Count == 0)
        {
            AutoSlayLog.Action($"[SpearGuardTest]: All {_passed.Count} tests passed!");
            return;
        }
        AutoSlayLog.Warn($"[SpearGuardTest]: {_failures.Count} test(s) failed:");
        foreach (var (name, ex) in _failures)
            AutoSlayLog.Warn($"  - {name}: {ex.Message}");
    }

    private async Task<(CombatState combat, IReadOnlyList<Player> players)> NewCombatAsync(string seed, CardTestAttribute attr)
    {
        if (CombatManager.Instance.DebugOnlyGetState() != null)
            CombatManager.Instance.Reset(true);

        var characterType = attr.CharacterType ?? typeof(Ironclad);
        var characterModel = (CharacterModel)ModelDb.GetById<AbstractModel>(ModelDb.GetId(characterType));

        var newPlayers = Enumerable.Range(1, Math.Max(1, attr.PlayerCount))
            .Select(netId => Player.CreateForNewRun(characterModel, UnlockState.all, (ulong)netId))
            .ToList();

        _run = CreateRunStateForTest(newPlayers, seed);
        _run.AppendToMapPointHistory(MapPointType.Monster, RoomType.Monster, null);

        RunManager.Instance.SetUpTest(_run, new NetSingleplayerGameService(), shouldSave: false);
        LocalContext.NetId = RunManager.Instance.NetService.NetId;
        var players = _run.Players.ToList();
        var player = players[0];

        var encounter = attr.EncounterType != null
            ? ((EncounterModel)ModelDb.GetById<AbstractModel>(ModelDb.GetId(attr.EncounterType))).ToMutable()
            : ModelDb.AllEncounters.First().ToMutable();
        encounter.DebugRandomizeRng();

        var combat = CreateCombatState(encounter, _run);
        foreach (var p in players) combat.AddPlayer(p);

        if (!encounter.HaveMonstersBeenGenerated)
            encounter.GenerateMonstersWithSlots(_run);
        foreach (var (monster, slot) in encounter.MonstersWithSlots)
        {
            monster.AssertMutable();
            combat.AddCreature(combat.CreateCreature(monster, CombatSide.Enemy, slot));
        }
        combat.SortEnemiesBySlotName();

        CombatManager.Instance.SetUpCombat(combat);
        CombatManager.Instance.AfterCombatRoomLoaded();

        var sw = System.Diagnostics.Stopwatch.StartNew();
        while (!CombatManager.Instance.IsInProgress && sw.Elapsed < TimeSpan.FromSeconds(10))
            await Task.Yield();
        if (!CombatManager.Instance.IsInProgress)
            throw new InvalidOperationException("Combat never reached IsInProgress after AfterCombatRoomLoaded.");
        while (player.PlayerCombatState?.Phase != PlayerTurnPhase.Play && sw.Elapsed < TimeSpan.FromSeconds(10))
            await Task.Yield();

        return (combat, players);
    }

    private void EndCombat()
    {
        try { CombatManager.Instance.Reset(true); } catch { }
        try
        {
            RunManager.Instance.State = null;
            LocalContext.NetId = null;
        }
        catch { }
    }

    private static RunState CreateRunStateForTest(IReadOnlyList<Player> players, string seed)
    {
        var method = typeof(RunState).GetMethod("CreateForTest", BindingFlags.Public | BindingFlags.Static)
                     ?? throw new MissingMethodException("RunState.CreateForTest not found");
        var args = method.GetParameters()
            .Select(p => p.Name switch
            {
                "players" => players,
                "seed" => seed,
                _ => p.HasDefaultValue ? p.DefaultValue : null
            })
            .ToArray();
        return (RunState)method.Invoke(null, args)!;
    }

    private static CombatState CreateCombatState(EncounterModel encounter, RunState run)
    {
        var ctor = typeof(CombatState).GetConstructors().First(c => c.GetParameters().Length > 0);
        var args = ctor.GetParameters().Select(p => p.Name switch
        {
            "encounter" => encounter,
            "runState" => run,
            "modifiers" => run.Modifiers,
            "badgeModels" => run.BadgeModels,
            "runModels" => typeof(RunState).GetProperty("RunModels")?.GetValue(run),
            "dominion" => typeof(RunState).GetProperty("Dominion")?.GetValue(run),
            "multiplayerScalingModel" => typeof(RunState).GetProperty("MultiplayerScalingModel")?.GetValue(run),
            _ => p.HasDefaultValue ? p.DefaultValue : null
        }).ToArray();
        return (CombatState)ctor.Invoke(args);
    }
}

public sealed class FirstCardSelector : ICardSelector
{
    public Task<IEnumerable<CardModel>> GetSelectedCards(
        IEnumerable<CardModel> options, int minSelect, int maxSelect)
    {
        var list = options.ToList();
        IEnumerable<CardModel> chosen = list.Take(maxSelect).ToList();
        return Task.FromResult(chosen);
    }

    public CardRewardSelection GetSelectedCardReward(
        IReadOnlyList<CardCreationResult> options,
        IReadOnlyList<CardRewardAlternative> alternatives)
    {
        return new CardRewardSelection { card = options.FirstOrDefault()?.Card };
    }
}
