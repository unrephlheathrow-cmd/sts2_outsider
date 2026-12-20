using LoneSwordKnight.Code.Cards.Ancient;
using LoneSwordKnight.Code.Cards.Basic;
using LoneSwordKnight.Code.Cards.Common;
using LoneSwordKnight.Code.Cards.Rare;
using LoneSwordKnight.Code.Cards.Token;
using LoneSwordKnight.Code.Cards.Uncommon;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Keywords;
using LoneSwordKnight.Code.Potions;
using LoneSwordKnight.Code.Powers;
using LoneSwordKnight.Code.Relics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Encounters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Tests;

public sealed class LoneSwordKnightTests
{
    [CardTest(typeof(Character.LoneSwordKnight))]
    public IEnumerable<CardTestCase> PlayAllLoneSwordKnightCards(CharacterModel character)
    {
        return character.CardPool.AllCards.Select(model => new CardTestCase(model.GetType().Name, async ctx =>
        {
            var card = ctx.Combat.CreateCard(model, ctx.Player);
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, ctx.Player);

            var title = card.Title;
            var description = card.GetDescriptionForPile(PileType.Hand);
            Assert.IsTrue(!string.IsNullOrEmpty(title) && !title.Contains(card.Id.Entry),
                $"Title for {card.Id.Entry} looks unresolved: '{title}'.");
            Assert.IsTrue(!string.IsNullOrEmpty(description) && !description.Contains(card.Id.Entry),
                $"Description for {card.Id.Entry} looks unresolved: '{description}'.");
            Assert.IsTrue(!description.Contains('{') && !description.Contains('}'),
                $"Description for {card.Id.Entry} contains unresolved SmartFormat braces: '{description}'.");

            if (card.IsUpgradable)
            {
                var upgraded = ctx.Combat.CreateCard(model, ctx.Player);
                CardCmd.Upgrade(upgraded);
                var upgDesc = upgraded.GetDescriptionForPile(PileType.Hand);
                Assert.IsTrue(!string.IsNullOrEmpty(upgDesc) && !upgDesc.Contains('{') && !upgDesc.Contains('}'),
                    $"Upgraded description for {card.Id.Entry} contains unresolved braces: '{upgDesc}'.");
            }

            var target = card.TargetType == TargetType.AnyEnemy
                ? ctx.Combat.HittableEnemies.FirstOrDefault()
                : null;
            if (target != null)
            {
                await CreatureCmd.SetMaxHp(target, 9999);
                await CreatureCmd.SetCurrentHp(target, 9999);
            }

            await ctx.PlayCard(card, target);

            PlayerCmd.EndTurn(ctx.Player, false);

            var card2 = ctx.Combat.CreateCard(model, ctx.Player);
            await CardPileCmd.AddGeneratedCardToCombat(card2, PileType.Draw, ctx.Player, CardPilePosition.Top);
            await CardPileCmd.Draw(new BlockingPlayerChoiceContext(), ctx.Player);

            var card3 = ctx.Combat.CreateCard(model, ctx.Player);
            await CardPileCmd.AddGeneratedCardToCombat(card3, PileType.Hand, ctx.Player);
            await CardCmd.Exhaust(new BlockingPlayerChoiceContext(), card3);

            var card4 = ctx.Combat.CreateCard(model, ctx.Player);
            await CardPileCmd.AddGeneratedCardToCombat(card4, PileType.Hand, ctx.Player);
            await CardCmd.Discard(new BlockingPlayerChoiceContext(), card4);

            var strike = ctx.Combat.CreateCard(ModelDb.Card<StrikeIronclad>(), ctx.Player);
            var defend = ctx.Combat.CreateCard(ModelDb.Card<DefendIronclad>(), ctx.Player);
            await CardPileCmd.AddGeneratedCardToCombat(strike, PileType.Hand, ctx.Player);
            await CardPileCmd.AddGeneratedCardToCombat(defend, PileType.Hand, ctx.Player);
            await ctx.PlayCard(strike, target);
            await ctx.PlayCard(defend, null);
        }));
    }

    [CardTest(typeof(Character.LoneSwordKnight))]
    public async Task FeintStepAppliesCalculatedMarkWithoutCrashing(TestContext ctx)
    {
        await ctx.ClearHand();
        var enemy = ctx.Combat.HittableEnemies.First();
        var feintStep = await ctx.AddCardToHand<FeintStep>(); // Retrieve (1 keyword)
        await ctx.AddCardToHand<Hawkeye>(); // Exhaust (2nd keyword)

        await ctx.PlayCard(feintStep, enemy);
        Assert.AreEqual(12, enemy.GetMarkAmount(), "FeintStep with 2 distinct keywords should apply 12 Mark.");
    }

    [CardTest(typeof(Character.LoneSwordKnight))]
    public async Task SwordAuraRespectsUpgradedBaseCost(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);
        await PowerCmd.Apply<SwordAuraPower>(choice, ctx.Player.Creature, 5m, ctx.Player.Creature, null);

        var upgradedCatchBreath = await ctx.AddCardToHand<CatchBreath>();
        CardCmd.Upgrade(upgradedCatchBreath); // 2C -> 1C upgraded base cost
        var hpBefore = enemy.CurrentHp;
        await ctx.PlayCard(upgradedCatchBreath);
        Assert.AreEqual(hpBefore, enemy.CurrentHp, "Upgraded 1-cost CatchBreath+ must NOT trigger SwordAuraPower.");

        var baseCatchBreath = await ctx.AddCardToHand<CatchBreath>(); // 2C base cost
        await ctx.PlayCard(baseCatchBreath);
        Assert.AreEqual(hpBefore - 5, enemy.CurrentHp, "Unupgraded 2-cost CatchBreath must trigger SwordAuraPower.");
    }

    [CardTest(typeof(Character.LoneSwordKnight), typeof(CorpseSlugsNormal), playerCount: 2)]
    public async Task UnstoppableOnlyTriggersOnOwnerKill(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var p1 = ctx.Players[0];
        var p2 = ctx.Players[1];
        var enemies = ctx.Combat.HittableEnemies.ToList();
        Assert.IsTrue(enemies.Count >= 2, "Expected multi-enemy encounter.");

        await LoneSwordCmd.ExitStance(choice, p1);
        await PowerCmd.Apply<UnstoppablePower>(choice, p1.Creature, 1m, p1.Creature, null);

        // Teammate P2 kills Enemy 0 -> P1 must NOT enter Two-Handed.
        await CreatureCmd.SetCurrentHp(enemies[0], 1);
        var p2Strike = await ctx.AddCardToHand<StrikeLoneSword>(p2);
        await ctx.PlayCard(p2Strike, enemies[0]);
        Assert.IsTrue(!enemies[0].IsAlive, "Precondition: P2 should kill Enemy 0.");
        Assert.AreEqual(StanceType.None, p1.Creature.GetCurrentStance(), "Teammate kill must NOT trigger P1 UnstoppablePower.");

        // P1 kills Enemy 1 -> P1 enters Two-Handed (and keeps another enemy alive so combat doesn't end).
        var extraEnemy = enemies.Count > 2 ? enemies[2] : null;
        if (extraEnemy != null)
        {
            await CreatureCmd.SetCurrentHp(enemies[1], 1);
            var p1Strike = await ctx.AddCardToHand<StrikeLoneSword>(p1);
            await ctx.PlayCard(p1Strike, enemies[1]);
            Assert.IsTrue(!enemies[1].IsAlive, "Precondition: P1 should kill Enemy 1.");
            Assert.AreEqual(StanceType.TwoHanded, p1.Creature.GetCurrentStance(), "Owner kill must trigger UnstoppablePower into Two-Handed.");
        }
    }

    [CardTest(typeof(Character.LoneSwordKnight))]
    public async Task ArtifactBlockedMarkDoesNotTriggerOnMarkApplied(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemy = ctx.Combat.HittableEnemies.First();
        await PowerCmd.Apply<ArtifactPower>(choice, enemy, 1m, enemy, null);
        await PowerCmd.Apply<HummingBladePower>(choice, ctx.Player.Creature, 2m, ctx.Player.Creature, null);
        var twp = await ctx.AddCardToDiscard<ThousandWeightPoint>();

        var handBefore = ctx.Player.GetHand().Count;
        await LoneSwordCmd.ApplyMark(choice, enemy, 5, ctx.Player.Creature, null);

        Assert.AreEqual(0, enemy.GetMarkAmount(), "Artifact should block Mark.");
        Assert.AreEqual(handBefore, ctx.Player.GetHand().Count, "HummingBlade must not draw when Artifact blocks Mark.");
        Assert.AreEqual(PileType.Discard, twp.Pile?.Type, "ThousandWeightPoint must remain in Discard when Artifact blocks Mark.");
    }

    [CardTest(typeof(Character.LoneSwordKnight), typeof(CorpseSlugsNormal))]
    public async Task RaiseBladeExpandsRandomAndPervasiveThrust(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemies = ctx.Combat.HittableEnemies.ToList();
        Assert.IsTrue(enemies.Count >= 2, "Expected multi-enemy encounter.");
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }

        // 1. RandomEnemy attack (Feint) should hit ALL enemies under RaiseBlade.
        await PowerCmd.Apply<AllEnemyNextAttackPower>(choice, ctx.Player.Creature, 1m, ctx.Player.Creature, null);
        var feint = await ctx.AddCardToHand<Feint>();
        await ctx.PlayCard(feint);
        Assert.IsTrue(enemies.All(e => e.CurrentHp < 500), "Feint under RaiseBlade must damage ALL enemies.");

        // 2. PervasiveThrust should deal per-enemy Block-based damage under RaiseBlade (not 0).
        foreach (var e in enemies)
        {
            await CreatureCmd.SetCurrentHp(e, 500);
            await CreatureCmd.GainBlock(e, 20m, ValueProp.Unpowered, null);
        }
        await PowerCmd.Apply<AllEnemyNextAttackPower>(choice, ctx.Player.Creature, 1m, ctx.Player.Creature, null);
        var thrust = await ctx.AddCardToHand<PervasiveThrust>();
        await ctx.PlayCard(thrust, enemies[0]);
        Assert.IsTrue(enemies.All(e => e.Block < 20), "PervasiveThrust under RaiseBlade must damage every enemy with Block.");
    }

    [CardTest(typeof(Character.LoneSwordKnight), typeof(CorpseSlugsNormal))]
    public async Task TwoHandedAndImpaleWorkCorrectlyWithHighStanceReplay(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        // Not in TwoHanded + HighStance + Impale: neither copy 0 nor copy 1 should self-double (19 + 19 = 38, NOT 19 + 38 = 57),
        // and TwoHanded remains active for the NEXT card.
        await LoneSwordCmd.ExitStance(choice, ctx.Player);
        await PowerCmd.Apply<HighStancePower>(choice, ctx.Player.Creature, 1m, ctx.Player.Creature, null);
        var impale = await ctx.AddCardToHand<Impale>();
        await ctx.PlayCard(impale, enemy);

        Assert.AreEqual(500 - 38, enemy.CurrentHp, "Impale replayed via HighStance must deal 19 + 19 (not self-doubled).");
        Assert.AreEqual(StanceType.TwoHanded, ctx.Player.Creature.GetCurrentStance(), "Impale should leave player in Two-Handed.");

        // Already in TwoHanded + HighStance + Strike (6 dmg): BOTH copies get 2x (12 + 12 = 24), then exit TwoHanded.
        var hpBefore = enemy.CurrentHp;
        await PowerCmd.Apply<HighStancePower>(choice, ctx.Player.Creature, 1m, ctx.Player.Creature, null);
        var strike = await ctx.AddCardToHand<StrikeLoneSword>();
        await ctx.PlayCard(strike, enemy);

        Assert.AreEqual(hpBefore - 24, enemy.CurrentHp, "Both copies of a HighStance-replayed Strike in TwoHanded must deal 2x.");
        Assert.AreEqual(StanceType.None, ctx.Player.Creature.GetCurrentStance(), "TwoHanded must exit after final replay copy.");
    }

    [CardTest(typeof(Character.LoneSwordKnight))]
    public Task AllRelicsHaveResolvedLocalization(TestContext ctx)
    {
        var relics = ctx.Player.Character.RelicPool.AllRelics.ToList();
        Assert.AreEqual(10, relics.Count, $"Expected 10 LoneSwordKnight relics, found {relics.Count}.");

        foreach (var model in relics)
        {
            var title = model.Title.GetFormattedText();
            var desc = model.DynamicDescription.GetFormattedText();
            var flavor = model.Flavor.GetFormattedText();
            Assert.IsTrue(!string.IsNullOrEmpty(title) && !title.Contains(model.Id.Entry),
                $"Relic title unresolved for {model.Id.Entry}: '{title}'.");
            Assert.IsTrue(!string.IsNullOrEmpty(desc) && !desc.Contains(model.Id.Entry) && !desc.Contains('{') && !desc.Contains('}'),
                $"Relic description unresolved for {model.Id.Entry}: '{desc}'.");
            Assert.IsTrue(!string.IsNullOrEmpty(flavor) && !flavor.Contains(model.Id.Entry),
                $"Relic flavor unresolved for {model.Id.Entry}: '{flavor}'.");
        }

        return Task.CompletedTask;
    }

    [CardTest(typeof(Character.LoneSwordKnight))]
    public async Task PinnacleFormPreservesAllFourEnemyDebuffs(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        await PowerCmd.Apply<GrandmasterFormPower>(choice, ctx.Player.Creature, 1m, ctx.Player.Creature, null);
        await PowerCmd.Apply<VulnerablePower>(choice, enemy, 2m, ctx.Player.Creature, null);
        await PowerCmd.Apply<WeakPower>(choice, enemy, 2m, ctx.Player.Creature, null);
        await PowerCmd.Apply<PoisonPower>(choice, enemy, 6m, ctx.Player.Creature, null);
        await LoneSwordCmd.ApplyMark(choice, enemy, 12, ctx.Player.Creature, null);

        await LoneSwordCmd.TriggerMark(choice, ctx.Player, enemy, 1, null);
        Assert.AreEqual(12, enemy.GetMarkAmount(), "Pinnacle Form must keep Mark at full value after triggering.");

        await PowerCmd.Decrement(enemy.GetPower<VulnerablePower>()!);
        await PowerCmd.TickDownDuration(enemy.GetPower<WeakPower>()!);
        await PowerCmd.Decrement(enemy.GetPower<PoisonPower>()!);
        await PowerCmd.ModifyAmount(choice, enemy.GetPower<PoisonPower>()!, -3m, ctx.Player.Creature, null);
        await PowerCmd.Remove(enemy.GetPower<MarkPower>()!);

        Assert.AreEqual(2, enemy.GetPowerAmount<VulnerablePower>(), "Pinnacle Form must keep Vulnerable unchanged.");
        Assert.AreEqual(2, enemy.GetPowerAmount<WeakPower>(), "Pinnacle Form must keep Weak unchanged.");
        Assert.AreEqual(6, enemy.GetPowerAmount<PoisonPower>(), "Pinnacle Form must keep Poison unchanged.");
        Assert.AreEqual(12, enemy.GetMarkAmount(), "Pinnacle Form must keep Mark unchanged on Remove.");
    }

    [CardTest(typeof(Character.LoneSwordKnight))]
    public async Task FocusMindRestoresEnergyToMaxWithoutLoweringExcess(TestContext ctx)
    {
        var combatState = ctx.Player.PlayerCombatState!;
        combatState.Energy = 0;

        var focus = await ctx.AddCardToHand<FocusMind>();
        await ctx.PlayCard(focus);
        Assert.AreEqual(combatState.MaxEnergy, combatState.Energy, "FocusMind must restore Energy to MaxEnergy.");

        var upgraded = await ctx.AddCardToHand<FocusMind>();
        CardCmd.Upgrade(upgraded);
        Assert.IsTrue(!upgraded.Keywords.Contains(CardKeyword.Exhaust), "Upgraded FocusMind must not Exhaust.");
        combatState.Energy = combatState.MaxEnergy + 2;
        await ctx.PlayCard(upgraded);
        Assert.AreEqual(combatState.MaxEnergy + 2, combatState.Energy, "FocusMind must not lower Energy already above MaxEnergy.");
    }

    [CardTest(typeof(Character.LoneSwordKnight))]
    public async Task HighGuardDrawsAndEntersTwoHanded(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        await LoneSwordCmd.ExitStance(choice, ctx.Player);
        await CardPileCmd.AddGeneratedCardToCombat(
            ctx.Combat.CreateCard(ModelDb.Card<StrikeLoneSword>(), ctx.Player),
            PileType.Draw, ctx.Player, CardPilePosition.Top);
        await CardPileCmd.AddGeneratedCardToCombat(
            ctx.Combat.CreateCard(ModelDb.Card<DefendLoneSword>(), ctx.Player),
            PileType.Draw, ctx.Player, CardPilePosition.Top);

        var handBefore = ctx.Player.GetHand().Count;
        var card = await ctx.AddCardToHand<HighGuard>();
        await ctx.PlayCard(card);

        Assert.AreEqual(handBefore + 1, ctx.Player.GetHand().Count, "HighGuard should draw 1 card.");
        Assert.AreEqual(StanceType.TwoHanded, ctx.Player.Creature.GetCurrentStance(), "HighGuard must enter Two-Handed Stance.");
    }

    [CardTest(typeof(Character.LoneSwordKnight))]
    public async Task DispatchGrantsRetainAndRetrieveAndDecrementsOverThreeTurns(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        await ctx.ClearHand();
        var strike = await ctx.AddCardToHand<StrikeLoneSword>();

        var dispatch = await ctx.AddCardToHand<Dispatch>();
        await ctx.PlayCard(dispatch);
        var power = ctx.Player.Creature.GetPower<DispatchPower>();
        Assert.IsTrue(power != null && power.Amount == 3, "Dispatch must apply 3 stacks of DispatchPower.");

        await power!.BeforeSideTurnEnd(choice, CombatSide.Player, [ctx.Player.Creature]);
        Assert.IsTrue(strike.Keywords.Contains(CardKeyword.Retain), "Dispatch must add Retain.");
        Assert.IsTrue(strike.Keywords.Contains(LoneSwordKeywords.Retrieve), "Dispatch must add Retrieve.");
        Assert.AreEqual(2, power.Amount, "DispatchPower must decrement to 2 after first turn end.");

        await power.BeforeSideTurnEnd(choice, CombatSide.Player, [ctx.Player.Creature]);
        Assert.AreEqual(1, power.Amount, "DispatchPower must decrement to 1 after second turn end.");

        await power.BeforeSideTurnEnd(choice, CombatSide.Player, [ctx.Player.Creature]);
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<DispatchPower>(), "DispatchPower must expire after third turn end.");
    }

    [CardTest(typeof(Character.LoneSwordKnight))]
    public async Task GoldSwordTasselAllowsFirstManualCautiousAsPassive(TestContext ctx)
    {
        var relic = ModelDb.Relic<GoldSwordTassel>().ToMutable();
        await RelicCmd.Obtain(relic, ctx.Player);
        await relic.BeforeCombatStart();

        var c1 = await ctx.AddCardToHand<Maneuver>();
        var c2 = await ctx.AddCardToHand<Maneuver>();
        var c3 = await ctx.AddCardToHand<Maneuver>();

        Assert.IsTrue(c1.CanPlay(), "First Cautious card should be playable with GoldSwordTassel.");
        await ctx.PlayCardManually(c1);

        Assert.IsTrue(c2.CanPlay(), "Second Cautious card same turn should be playable after GoldSwordTassel consumed the first.");
        await ctx.PlayCardManually(c2);

        Assert.IsTrue(!c3.CanPlay(), "Third manual Cautious card same turn must be blocked.");
    }

    [CardTest(typeof(Character.LoneSwordKnight))]
    public Task AllPotionsHaveResolvedLocalization(TestContext ctx)
    {
        var potions = ModelDb.PotionPool<LoneSwordKnightPotionPool>().AllPotions.ToList();
        Assert.AreEqual(3, potions.Count, "LoneSwordKnight should have 3 character potions.");

        foreach (var model in potions)
        {
            var title = model.Title.GetFormattedText();
            var desc = model.DynamicDescription.GetFormattedText();
            Assert.IsTrue(!string.IsNullOrEmpty(title) && !title.Contains(model.Id.Entry),
                $"Title for {model.Id.Entry} looks unresolved: '{title}'.");
            Assert.IsTrue(!string.IsNullOrEmpty(desc) && !desc.Contains(model.Id.Entry),
                $"Description for {model.Id.Entry} looks unresolved: '{desc}'.");
            Assert.IsTrue(!desc.Contains('{') && !desc.Contains('}'),
                $"Description for {model.Id.Entry} contains unresolved SmartFormat braces: '{desc}'.");
        }

        return Task.CompletedTask;
    }

    [CardTest(typeof(Character.LoneSwordKnight))]
    public async Task EyeOintmentPotionAddsFlawToHand(TestContext ctx)
    {
        await ctx.ClearHand();
        var potion = ModelDb.Potion<EyeOintmentPotion>().ToMutable();
        await PotionCmd.TryToProcure(potion, ctx.Player);

        await potion.OnUseWrapper(new BlockingPlayerChoiceContext(), ctx.Player.Creature);
        Assert.IsTrue(ctx.Player.GetHand().Any(c => c is Flaw),
            "EyeOintmentPotion must add a Flaw card to hand.");
    }

    [CardTest(typeof(Character.LoneSwordKnight))]
    public async Task FluorescentLiquidPotionApplies35Mark(TestContext ctx)
    {
        var enemy = ctx.Combat.HittableEnemies.First();
        var potion = ModelDb.Potion<FluorescentLiquidPotion>().ToMutable();
        await PotionCmd.TryToProcure(potion, ctx.Player);

        await potion.OnUseWrapper(new BlockingPlayerChoiceContext(), enemy);
        Assert.AreEqual(35, enemy.GetMarkAmount(),
            "FluorescentLiquidPotion must apply 35 Mark.");
    }
}
