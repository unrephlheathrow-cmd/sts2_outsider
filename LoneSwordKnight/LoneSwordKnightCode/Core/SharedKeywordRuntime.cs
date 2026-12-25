using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Core;

/// <summary>
/// Cross-mod coordinator stored in AppDomain using only BCL + sts2.dll types so that
/// Cautious (谨慎) and Retrieve (寻回) unify onto a single canonical CardKeyword enum value
/// and execute once via a deterministic single leader regardless of which mod(s) are loaded.
/// </summary>
public static class SharedKeywordRuntime
{
    private const string RegistryKey = "STS2_SHARED_KEYWORDS_CAUTIOUS_RETRIEVE_V1";
    private const string ModsKey = "mods";
    private const string LeaderKey = "leader";
    private const string CanonicalCautiousKey = "canonical_cautious";
    private const string CanonicalRetrieveKey = "canonical_retrieve";
    private const string CautiousStateKey = "cautious_state";
    private const string CanBypassKey = "cautious_can_bypass";
    private const string ConsumeBypassKey = "cautious_consume_bypass";

    private static Dictionary<string, object> GetRegistry()
    {
        if (AppDomain.CurrentDomain.GetData(RegistryKey) is Dictionary<string, object> existing)
            return existing;

        var created = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            [ModsKey] = new Dictionary<string, (CardKeyword LocalCautious, Action<CardKeyword> SetCautious, CardKeyword LocalRetrieve, Action<CardKeyword> SetRetrieve)>(StringComparer.Ordinal),
            [CautiousStateKey] = new ConditionalWeakTable<PlayerCombatState, int[]>(),
            [CanBypassKey] = new Dictionary<string, Func<Player, CardModel, bool>>(StringComparer.Ordinal),
            [ConsumeBypassKey] = new Dictionary<string, Func<Player, CardModel, bool>>(StringComparer.Ordinal),
        };
        AppDomain.CurrentDomain.SetData(RegistryKey, created);
        return created;
    }

    public static void RegisterAndUnifyMod(
        string modId,
        CardKeyword localCautious,
        Action<CardKeyword> setCautious,
        CardKeyword localRetrieve,
        Action<CardKeyword> setRetrieve)
    {
        lock (typeof(CardKeyword))
        {
            var reg = GetRegistry();
            var mods = (Dictionary<string, (CardKeyword LocalCautious, Action<CardKeyword> SetCautious, CardKeyword LocalRetrieve, Action<CardKeyword> SetRetrieve)>)reg[ModsKey];

            if (!mods.ContainsKey(modId))
                mods[modId] = (localCautious, setCautious, localRetrieve, setRetrieve);

            var leader = mods.Keys.OrderBy(k => k, StringComparer.Ordinal).First();
            var canonicalCautious = mods[leader].LocalCautious;
            var canonicalRetrieve = mods[leader].LocalRetrieve;

            reg[LeaderKey] = leader;
            reg[CanonicalCautiousKey] = canonicalCautious;
            reg[CanonicalRetrieveKey] = canonicalRetrieve;

            foreach (var entry in mods.Values)
            {
                entry.SetCautious(canonicalCautious);
                entry.SetRetrieve(canonicalRetrieve);
            }
        }
    }

    public static void RegisterCautiousBypass(
        string modId,
        Func<Player, CardModel, bool> canBypass,
        Func<Player, CardModel, bool> consumeBypass)
    {
        lock (typeof(CardKeyword))
        {
            var reg = GetRegistry();
            ((Dictionary<string, Func<Player, CardModel, bool>>)reg[CanBypassKey])[modId] = canBypass;
            ((Dictionary<string, Func<Player, CardModel, bool>>)reg[ConsumeBypassKey])[modId] = consumeBypass;
        }
    }

    public static bool IsLeader(string modId)
    {
        lock (typeof(CardKeyword))
        {
            var reg = GetRegistry();
            return !reg.TryGetValue(LeaderKey, out var leaderObj)
                   || leaderObj is not string leader
                   || string.Equals(leader, modId, StringComparison.Ordinal);
        }
    }

    public static CardKeyword CanonicalCautious
    {
        get
        {
            lock (typeof(CardKeyword))
            {
                var reg = GetRegistry();
                return reg.TryGetValue(CanonicalCautiousKey, out var val) && val is CardKeyword kw
                    ? kw
                    : default;
            }
        }
    }

    public static CardKeyword CanonicalRetrieve
    {
        get
        {
            lock (typeof(CardKeyword))
            {
                var reg = GetRegistry();
                return reg.TryGetValue(CanonicalRetrieveKey, out var val) && val is CardKeyword kw
                    ? kw
                    : default;
            }
        }
    }

    public static bool IsCautiousKeyword(CardKeyword keyword, CardKeyword localFallback)
    {
        if (keyword == default)
            return false;

        var canonical = CanonicalCautious;
        if ((canonical != default && keyword == canonical) || (localFallback != default && keyword == localFallback))
            return true;

        try
        {
            var entryKey = keyword.GetTitle().LocEntryKey;
            return string.Equals(entryKey, "CAUTIOUS.title", StringComparison.OrdinalIgnoreCase)
                   || entryKey.EndsWith("-CAUTIOUS.title", StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    public static bool IsRetrieveKeyword(CardKeyword keyword, CardKeyword localFallback)
    {
        if (keyword == default)
            return false;

        var canonical = CanonicalRetrieve;
        if ((canonical != default && keyword == canonical) || (localFallback != default && keyword == localFallback))
            return true;

        try
        {
            var entryKey = keyword.GetTitle().LocEntryKey;
            return string.Equals(entryKey, "RETRIEVE.title", StringComparison.OrdinalIgnoreCase)
                   || entryKey.EndsWith("-RETRIEVE.title", StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    public static bool HasCautious(CardModel card, CardKeyword localFallback) =>
        card.Keywords.Any(k => IsCautiousKeyword(k, localFallback));

    public static bool HasRetrieve(CardModel card, CardKeyword localFallback) =>
        card.Keywords.Any(k => IsRetrieveKeyword(k, localFallback));

    public static void OnBeforeSideTurnStart(
        string modId,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!IsLeader(modId) || side != CombatSide.Player)
            return;

        ConditionalWeakTable<PlayerCombatState, int[]> table;
        lock (typeof(CardKeyword))
            table = (ConditionalWeakTable<PlayerCombatState, int[]>)GetRegistry()[CautiousStateKey];

        foreach (var player in combatState.Players)
        {
            if (!participants.Contains(player.Creature) || player.PlayerCombatState is not { } state)
                continue;

            var slot = table.GetValue(state, static _ => [-1, 0]);
            slot[0] = state.TurnNumber;
            slot[1] = 0;
        }
    }

    public static bool ShouldPlay(
        string modId,
        CardModel card,
        AutoPlayType autoPlayType,
        CardKeyword localCautious)
    {
        if (!IsLeader(modId))
            return true;

        // Passive/auto plays (Stampede/惊逃, Simpleton/傻瓜, Cascade/倾泻, Sly/奇巧, etc.) are never restricted by Cautious.
        if (autoPlayType != AutoPlayType.None)
            return true;

        if (!HasCautious(card, localCautious))
            return true;

        if (card.Owner is not { PlayerCombatState: { } state } owner)
            return true;

        Func<Player, CardModel, bool>[] bypassChecks;
        ConditionalWeakTable<PlayerCombatState, int[]> table;
        lock (typeof(CardKeyword))
        {
            var reg = GetRegistry();
            bypassChecks = ((Dictionary<string, Func<Player, CardModel, bool>>)reg[CanBypassKey]).Values.ToArray();
            table = (ConditionalWeakTable<PlayerCombatState, int[]>)reg[CautiousStateKey];
        }

        foreach (var check in bypassChecks)
        {
            if (check(owner, card))
                return true;
        }

        var slot = table.GetValue(state, static _ => [-1, 0]);
        if (slot[0] != state.TurnNumber)
        {
            slot[0] = state.TurnNumber;
            slot[1] = 0;
        }

        return slot[1] == 0;
    }

    public static void OnBeforeCardPlayed(string modId, CardPlay cardPlay, CardKeyword localCautious)
    {
        if (!IsLeader(modId) || cardPlay.IsAutoPlay || !cardPlay.IsFirstInSeries)
            return;

        if (cardPlay.Card.Owner is not { PlayerCombatState: { } state } owner)
            return;

        if (!HasCautious(cardPlay.Card, localCautious))
            return;

        Func<Player, CardModel, bool>[] consumeChecks;
        ConditionalWeakTable<PlayerCombatState, int[]> table;
        lock (typeof(CardKeyword))
        {
            var reg = GetRegistry();
            consumeChecks = ((Dictionary<string, Func<Player, CardModel, bool>>)reg[ConsumeBypassKey]).Values.ToArray();
            table = (ConditionalWeakTable<PlayerCombatState, int[]>)reg[CautiousStateKey];
        }

        foreach (var consume in consumeChecks)
        {
            if (consume(owner, cardPlay.Card))
                return;
        }

        var slot = table.GetValue(state, static _ => [-1, 0]);
        if (slot[0] != state.TurnNumber)
        {
            slot[0] = state.TurnNumber;
            slot[1] = 0;
        }

        slot[1] = 1;
    }

    public static async Task OnAfterShuffle(
        string modId,
        PlayerChoiceContext choiceContext,
        Player shuffler,
        CardKeyword localRetrieve)
    {
        if (!IsLeader(modId) || CombatManager.Instance.IsOverOrEnding || shuffler.Creature.IsDead)
            return;

        var drawPile = PileType.Draw.GetPile(shuffler);
        var handPile = PileType.Hand.GetPile(shuffler);
        if (drawPile == null || handPile == null)
            return;

        var retrieveCards = drawPile.Cards
            .Where(c => HasRetrieve(c, localRetrieve))
            .ToList();

        if (retrieveCards.Count == 0)
            return;

        var availableSpace = Math.Max(0, CardPile.MaxCardsInHand - handPile.Cards.Count);
        if (availableSpace <= 0)
            return;

        var toMove = retrieveCards.Take(availableSpace).ToList();
        await CardPileCmd.Add(toMove, PileType.Hand);
    }
}
