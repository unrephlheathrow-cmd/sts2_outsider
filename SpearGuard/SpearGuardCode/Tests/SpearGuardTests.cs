using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Encounters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Cards.Basic;
using SpearGuard.Code.Cards.Common;
using SpearGuard.Code.Cards.Uncommon;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Core;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Keywords;
using SpearGuard.Code.Powers;
using SpearGuard.Code.Relics;

namespace SpearGuard.Code.Tests;

public sealed class SpearGuardTests
{
    [CardTest(typeof(Character.SpearGuard))]
    public IEnumerable<CardTestCase> PlayAllSpearGuardCards(CharacterModel character)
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

            var card2 = ctx.Combat.CreateCard(model, ctx.Player);
            await CardPileCmd.AddGeneratedCardToCombat(card2, PileType.Draw, ctx.Player, CardPilePosition.Top);
            await CardPileCmd.Draw(new BlockingPlayerChoiceContext(), ctx.Player);

            var card3 = ctx.Combat.CreateCard(model, ctx.Player);
            await CardPileCmd.AddGeneratedCardToCombat(card3, PileType.Hand, ctx.Player);
            await CardCmd.Exhaust(new BlockingPlayerChoiceContext(), card3);

            var card4 = ctx.Combat.CreateCard(model, ctx.Player);
            await CardPileCmd.AddGeneratedCardToCombat(card4, PileType.Hand, ctx.Player);
            await CardCmd.Discard(new BlockingPlayerChoiceContext(), card4);
        }));
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task TarnishedMedalAndCrossTurnCounterWork(TestContext ctx)
    {
        var medal = ctx.Player.Relics.OfType<TarnishedMedal>().Single();
        Assert.AreEqual(4, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "TarnishedMedal must grant 4 Plating at combat start.");
        Assert.AreEqual(0, ctx.Player.GetCrossTurnPlayCount(), "Initial cross-turn counter should be 0.");
        Assert.AreEqual(0, medal.DisplayAmount, "Medal display should start at 0.");

        var defend1 = await ctx.AddCardToHand<DefendSpearGuard>();
        var defend2 = await ctx.AddCardToHand<DefendSpearGuard>();
        await ctx.PlayCard(defend1);
        await ctx.PlayCard(defend2);

        Assert.AreEqual(2, ctx.Player.GetTurnPlayCount(), "Turn play count should be 2 on turn 1.");
        Assert.AreEqual(2, ctx.Player.GetCrossTurnPlayCount(), "Cross-turn counter should be 2.");
        Assert.AreEqual(2, medal.DisplayAmount, "Medal DisplayAmount should mirror cross-turn counter.");
        Assert.IsTrue(SpearGuardModel.IsCounterAtLeast(ctx.Player, 2), "Counter should be >= 2.");
        Assert.IsTrue(SpearGuardModel.IsCounterAtMost(ctx.Player, 2), "Counter should be <= 2.");
        Assert.IsTrue(!SpearGuardModel.IsCounterMultipleOf(ctx.Player, 3), "2 is not a multiple of 3.");

        await ctx.AdvanceToNextPlayerTurn();

        Assert.AreEqual(0, ctx.Player.GetTurnPlayCount(), "Turn play count must reset to 0 on turn 2.");
        Assert.AreEqual(2, ctx.Player.GetCrossTurnPlayCount(), "Cross-turn counter must persist across turns.");
        Assert.AreEqual(2, medal.DisplayAmount, "Medal DisplayAmount must remain 2 at start of turn 2.");

        var defend3 = await ctx.AddCardToHand<DefendSpearGuard>();
        await ctx.PlayCard(defend3);

        Assert.AreEqual(1, ctx.Player.GetTurnPlayCount(), "Turn play count should be 1 on turn 2 after 1 play.");
        Assert.AreEqual(3, ctx.Player.GetCrossTurnPlayCount(), "Cross-turn counter should advance to 3.");
        Assert.AreEqual(3, medal.DisplayAmount, "Medal DisplayAmount should update to 3.");
        Assert.IsTrue(SpearGuardModel.IsCounterMultipleOf(ctx.Player, 3), "3 should match multiple of 3.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task StandoffMultipliersDecayAndClearOnDeath(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemies = ctx.Combat.HittableEnemies.ToList();
        Assert.IsTrue(enemies.Count >= 2, "Expected multi-enemy encounter.");

        var enemyA = enemies[0];
        var enemyB = enemies[1];
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }

        await SpearGuardCmd.ApplyStandoff(choice, enemyA, 2, ctx.Player.Creature, null);
        Assert.IsTrue(enemyA.HasStandoff(), "Enemy A should have Standoff.");
        Assert.AreEqual(2, enemyA.GetStandoffAmount(), "Enemy A should have 2 Standoff.");
        Assert.IsTrue(!enemyB.HasStandoff(), "Enemy B should not have Standoff.");

        var playerToA = Hook.ModifyDamage(
            ctx.Player.RunState, ctx.Combat, enemyA, ctx.Player.Creature,
            10m, ValueProp.Move, null, null, ModifyDamageHookType.All, CardPreviewMode.None, out _);
        Assert.AreEqual(17.5m, playerToA, "Player attack vs Standoff enemy A must be 1.75x (17.5).");

        var bToPlayer = Hook.ModifyDamage(
            ctx.Player.RunState, ctx.Combat, ctx.Player.Creature, enemyB,
            10m, ValueProp.Move, null, null, ModifyDamageHookType.All, CardPreviewMode.None, out _);
        Assert.AreEqual(17.5m, bToPlayer, "Non-Standoff enemy B attack vs player must be 1.75x while A has Standoff.");

        var aToPlayer = Hook.ModifyDamage(
            ctx.Player.RunState, ctx.Combat, ctx.Player.Creature, enemyA,
            10m, ValueProp.Move, null, null, ModifyDamageHookType.All, CardPreviewMode.None, out _);
        Assert.AreEqual(10m, aToPlayer, "Standoff enemy A attack vs player must stay 1.0x.");

        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(1, enemyA.GetStandoffAmount(), "Standoff must decrement from 2 to 1 after enemy turn.");

        var bStrBeforeKill = enemyB.GetPowerAmount<StrengthPower>();
        var bToPlayerBeforeKill = Hook.ModifyDamage(
            ctx.Player.RunState, ctx.Combat, ctx.Player.Creature, enemyB,
            10m, ValueProp.Move, null, null, ModifyDamageHookType.All, CardPreviewMode.None, out _);
        Assert.AreEqual((10m + bStrBeforeKill) * 1.75m, bToPlayerBeforeKill,
            "Enemy B damage must still be 1.75x while Standoff enemy A is alive.");

        await CreatureCmd.Kill(enemyA);
        var bStrAfterKill = enemyB.GetPowerAmount<StrengthPower>();
        var bToPlayerAfterKill = Hook.ModifyDamage(
            ctx.Player.RunState, ctx.Combat, ctx.Player.Creature, enemyB,
            10m, ValueProp.Move, null, null, ModifyDamageHookType.All, CardPreviewMode.None, out _);
        Assert.AreEqual(10m + bStrAfterKill, bToPlayerAfterKill,
            $"Enemy B damage must revert to 1.0x once all Standoff enemies die (Strength={bStrAfterKill}).");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task UnarmedOverridesBaseDamageToFiveAndKeepsModifiers(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        await PowerCmd.Apply<StrengthPower>(choice, ctx.Player.Creature, 2m, ctx.Player.Creature, null);
        await SpearGuardCmd.ApplyUnarmed(choice, ctx.Player.Creature, 1, null);
        Assert.IsTrue(ctx.Player.Creature.IsUnarmed(), "Player should be Unarmed.");

        var lowStrike = ctx.Combat.CreateCard(ModelDb.Card<StrikeSpearGuard>(), ctx.Player);
        var boostedLowDmg = Hook.ModifyDamage(
            ctx.Player.RunState, ctx.Combat, enemy, ctx.Player.Creature,
            3m, ValueProp.Move, lowStrike, null, ModifyDamageHookType.All, CardPreviewMode.None, out _);
        Assert.AreEqual(7m, boostedLowDmg, "Unarmed must raise base 3 damage to 5 before applying +2 Strength (7).");

        await CardPileCmd.AddGeneratedCardToCombat(lowStrike, PileType.Hand, ctx.Player);
        var hpBefore = enemy.CurrentHp;
        await ctx.PlayCard(lowStrike, enemy);

        Assert.AreEqual(hpBefore - 7, enemy.CurrentHp, "Strike under Unarmed + 2 Strength must deal 7 damage.");
        Assert.IsTrue(!ctx.Player.Creature.IsUnarmed(), "Unarmed must be consumed after playing the next Attack card.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task LinkedTriggersOthersOnlyDiscardsWithoutCountingPlay(TestContext ctx)
    {
        await ctx.ClearHand();
        var card1 = await ctx.AddCardToHand<DefendSpearGuard>();
        var card2 = await ctx.AddCardToHand<DefendSpearGuard>();
        var normalCard = await ctx.AddCardToHand<DefendSpearGuard>();
        card1.AddKeyword(SpearGuardKeywords.Linked);
        card2.AddKeyword(SpearGuardKeywords.Linked);

        await ctx.PlayCard(card1);

        Assert.AreEqual(PileType.Discard, card2.Pile?.Type, "Other Linked card in hand must be discarded by Linked dispatch.");
        Assert.AreEqual(PileType.Hand, normalCard.Pile?.Type, "Non-Linked card in hand must remain untouched.");
        Assert.AreEqual(1, ctx.Player.GetTurnPlayCount(), "Only the manually played Linked card counts toward turn plays.");
        Assert.AreEqual(1, ctx.Player.GetCrossTurnPlayCount(), "Only the manually played Linked card counts toward cross-turn counter.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task RetrieveMovesCardFromDiscardToHandOnShuffle(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        await ctx.ClearHand();

        var drawCards = ctx.Player.GetDrawPile().ToList();
        if (drawCards.Count > 0)
            await CardPileCmd.Add(drawCards, PileType.Discard);

        var retrieveCard = await ctx.AddCardToDiscard<DefendSpearGuard>();
        retrieveCard.AddKeyword(SpearGuardKeywords.Retrieve);

        await CardPileCmd.ShuffleIfNecessary(choice, ctx.Player);

        Assert.AreEqual(PileType.Hand, retrieveCard.Pile?.Type,
            "Card with Retrieve must move directly from discard/draw to hand upon shuffle.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task SpearThrustAppliesStandoffBeforeDamage(TestContext ctx)
    {
        var enemies = ctx.Combat.HittableEnemies.ToList();
        var enemy = enemies[0];
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        var thrust = await ctx.AddCardToHand<SpearThrust>();
        Assert.AreEqual(2, thrust.EnergyCost.GetWithModifiers(CostModifiers.All), "Base SpearThrust cost should be 2.");
        await ctx.PlayCard(thrust, enemy);
        Assert.AreEqual(1, enemy.GetStandoffAmount(), "SpearThrust must apply 1 Standoff.");
        Assert.AreEqual(500 - 14, enemy.CurrentHp, "SpearThrust base 8 must benefit from Standoff 1.75x (14).");

        var upgThrust = await ctx.AddCardToHand<SpearThrust>();
        CardCmd.Upgrade(upgThrust);
        Assert.AreEqual(1, upgThrust.EnergyCost.GetWithModifiers(CostModifiers.All), "Upgraded SpearThrust cost should be 1.");
        var hpBefore = enemy.CurrentHp;
        await ctx.PlayCard(upgThrust, enemy);
        Assert.AreEqual(hpBefore - 17, enemy.CurrentHp, "Upgraded SpearThrust base 10 must benefit from Standoff 1.75x (floor 17.5 = 17).");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task WildThrustPrioritizesStandoffAndFallsBackOnKill(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemies = ctx.Combat.HittableEnemies.ToList();
        Assert.IsTrue(enemies.Count >= 2, "Expected multi-enemy encounter.");

        var standoffEnemy = enemies[0];
        var otherEnemies = enemies.Skip(1).ToList();
        await CreatureCmd.SetMaxHp(standoffEnemy, 5);
        await CreatureCmd.SetCurrentHp(standoffEnemy, 5);
        foreach (var e in otherEnemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }

        await SpearGuardCmd.ApplyStandoff(choice, standoffEnemy, 1, ctx.Player.Creature, null);

        var wildThrust = await ctx.AddCardToHand<WildThrust>();
        await ctx.PlayCard(wildThrust);

        Assert.IsTrue(!standoffEnemy.IsAlive, "WildThrust first hit must prioritize and kill the Standoff enemy.");
        Assert.IsTrue(otherEnemies.Any(e => e.CurrentHp < 500),
            "WildThrust second hit must fall back to a remaining living enemy.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task ShaftSweepDiscountsNextStandoffApplierOnly(TestContext ctx)
    {
        var enemies = ctx.Combat.HittableEnemies.ToList();
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }

        var sweep = await ctx.AddCardToHand<ShaftSweep>();
        var advance = await ctx.AddCardToHand<Advance>();
        var triple = await ctx.AddCardToHand<TripleThrust>();

        await ctx.PlayCard(sweep);
        Assert.AreEqual(1, ctx.Player.Creature.GetPowerAmount<StandoffDiscountPower>(),
            "ShaftSweep must apply 1 StandoffDiscountPower.");
        Assert.AreEqual(0, advance.EnergyCost.GetWithModifiers(CostModifiers.All),
            "Advance (IStandoffApplierCard) must be discounted from 1 to 0.");
        Assert.AreEqual(2, triple.EnergyCost.GetWithModifiers(CostModifiers.All),
            "TripleThrust (not an applier) must NOT be discounted.");

        await ctx.PlayCard(advance, enemies[0]);
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<StandoffDiscountPower>(),
            "StandoffDiscountPower must be consumed after playing a Standoff applier.");
        Assert.AreEqual(1, (await ctx.AddCardToHand<Advance>()).EnergyCost.GetWithModifiers(CostModifiers.All),
            "Subsequent Advance must cost 1 again.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task TripleThrustAndTrippingSpearConditions(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemies = ctx.Combat.HittableEnemies.ToList();
        Assert.IsTrue(enemies.Count >= 2, "Expected multi-enemy encounter.");
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }

        var enemyA = enemies[0];
        var enemyB = enemies[1];

        // TripleThrust: 2 hits without Standoff, 3 hits with Standoff (8 * 1.75 = 14 -> 42)
        var t1 = await ctx.AddCardToHand<TripleThrust>();
        await ctx.PlayCard(t1, enemyB);
        Assert.AreEqual(500 - 16, enemyB.CurrentHp, "TripleThrust without Standoff must hit 2 times (16).");

        await SpearGuardCmd.ApplyStandoff(choice, enemyA, 2, ctx.Player.Creature, null);
        var t2 = await ctx.AddCardToHand<TripleThrust>();
        await ctx.PlayCard(t2, enemyA);
        Assert.AreEqual(500 - 42, enemyA.CurrentHp, "TripleThrust against Standoff must hit 3 times (14 * 3 = 42).");

        // Advance turn -> previous turn ended with Attack, so first card of new turn must NOT trigger TrippingSpear
        await ctx.AdvanceToNextPlayerTurn();
        var trip1 = await ctx.AddCardToHand<TrippingSpear>();
        await ctx.PlayCard(trip1, enemyB);
        Assert.AreEqual(0, enemyB.GetPowerAmount<VulnerablePower>(),
            "TrippingSpear must NOT carry over previous turn's Attack.");
        Assert.AreEqual(0, enemyB.GetPowerAmount<WeakPower>(),
            "TrippingSpear must NOT apply Weak across turns.");

        // Same turn right after an Attack -> MUST trigger Vulnerable + Weak
        var trip2 = await ctx.AddCardToHand<TrippingSpear>();
        await ctx.PlayCard(trip2, enemyB);
        Assert.AreEqual(1, enemyB.GetPowerAmount<VulnerablePower>(),
            "TrippingSpear after same-turn Attack must apply 1 Vulnerable.");
        Assert.AreEqual(1, enemyB.GetPowerAmount<WeakPower>(),
            "TrippingSpear after same-turn Attack must apply 1 Weak.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task TurnaroundThrustHitsSingleAndUpgradesBoth(TestContext ctx)
    {
        var enemies = ctx.Combat.HittableEnemies.ToList();
        var target = enemies[0];
        await CreatureCmd.SetMaxHp(target, 500);
        await CreatureCmd.SetCurrentHp(target, 500);

        foreach (var extra in enemies.Skip(1))
            await CreatureCmd.Kill(extra);

        var hpBeforeBase = target.CurrentHp;
        var baseCard = await ctx.AddCardToHand<TurnaroundThrust>();
        await ctx.PlayCard(baseCard, target);
        Assert.AreEqual(hpBeforeBase - 16, target.CurrentHp,
            "TurnaroundThrust on single enemy must hit 6 + 10 = 16.");

        var hpBeforeUpg = target.CurrentHp;
        var upgCard = await ctx.AddCardToHand<TurnaroundThrust>();
        CardCmd.Upgrade(upgCard);
        await ctx.PlayCard(upgCard, target);
        Assert.AreEqual(hpBeforeUpg - 18, target.CurrentHp,
            "Upgraded TurnaroundThrust on single enemy must hit 7 + 11 = 18.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task FlyingLancePriorityClearsUnarmedBeforeLingeringMightAndTopsDeckOnlyOnPlay(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemies = ctx.Combat.HittableEnemies.ToList();
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }

        // Part A: Active play tops draw pile and applies Unarmed
        await ctx.ClearHand();
        var lanceA = await ctx.AddCardToHand<FlyingLance>();
        await ctx.PlayCard(lanceA);
        Assert.IsTrue(ctx.Player.Creature.IsUnarmed(), "Playing FlyingLance must grant Unarmed.");
        Assert.AreEqual(lanceA, ctx.Player.GetDrawPile().FirstOrDefault(),
            "Actively played FlyingLance must go to top of draw pile.");
        Assert.IsTrue(enemies.All(e => e.CurrentHp == 485), "FlyingLance must deal 15 AoE damage.");

        // Part B: With Unarmed active, LingeringMight (left), FlyingLance (right), LureFoe, Leeway (source)
        // Playing Leeway must trigger FlyingLance FIRST (clearing Unarmed), then LingeringMight deals full 8 (not 5),
        // FlyingLance goes to Discard (not Draw top), LureFoe applies 3 Vulnerable (excluding Leeway), counters increment by 1.
        await ctx.ClearHand();
        var turnBefore = ctx.Player.GetTurnPlayCount();
        var crossBefore = ctx.Player.GetCrossTurnPlayCount();
        var totalHpBeforeB = enemies.Sum(e => e.CurrentHp);

        var mightB = await ctx.AddCardToHand<LingeringMight>();
        var lanceB = await ctx.AddCardToHand<FlyingLance>();
        var lureB = await ctx.AddCardToHand<LureFoe>();
        var leewayB = await ctx.AddCardToHand<Leeway>();

        await ctx.PlayCard(leewayB);

        Assert.IsTrue(!ctx.Player.Creature.IsUnarmed(), "Linked FlyingLance must clear Unarmed.");
        Assert.AreEqual(totalHpBeforeB - 8, enemies.Sum(e => e.CurrentHp),
            "LingeringMight triggered after priority FlyingLance must deal full 8 damage (not 5).");
        Assert.AreEqual(PileType.Discard, lanceB.Pile?.Type,
            "Linked-triggered FlyingLance must go to Discard, NOT top of draw pile.");
        Assert.AreEqual(PileType.Discard, mightB.Pile?.Type, "Triggered LingeringMight must go to Discard.");
        Assert.AreEqual(PileType.Discard, lureB.Pile?.Type, "Triggered LureFoe must go to Discard.");
        Assert.AreEqual(3, enemies.Sum(e => e.GetPowerAmount<VulnerablePower>()),
            "LureFoe must apply total Vulnerable equal to triggered Linked cards (3, excluding Leeway).");
        Assert.AreEqual(1, enemies.Count(e => e.GetPowerAmount<VulnerablePower>() == 3),
            "LureFoe must apply all 3 Vulnerable to a single random enemy.");
        Assert.AreEqual(turnBefore + 1, ctx.Player.GetTurnPlayCount(), "Linked triggers must NOT count toward TurnPlayCount.");
        Assert.AreEqual(crossBefore + 1, ctx.Player.GetCrossTurnPlayCount(), "Linked triggers must NOT count toward CrossTurnPlayCount.");

        // Part C: With Unarmed active, actively playing LingeringMight resolves its own 5 dmg BEFORE triggering FlyingLance
        await ctx.ClearHand();
        await PowerCmd.Remove<VulnerablePower>(enemies[0]);
        await SpearGuardCmd.ApplyUnarmed(choice, ctx.Player.Creature, 1, null);
        var mightC = await ctx.AddCardToHand<LingeringMight>();
        var lanceC = await ctx.AddCardToHand<FlyingLance>();
        var hpBeforeC = enemies[0].CurrentHp;
        await ctx.PlayCard(mightC, enemies[0]);
        Assert.AreEqual(hpBeforeC - 5, enemies[0].CurrentHp,
            "Actively played LingeringMight must resolve its own damage under Unarmed (5) before Linked triggers fire.");
        Assert.AreEqual(PileType.Discard, lanceC.Pile?.Type, "FlyingLance should still trigger and discard afterward.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task ResonantSpearTargetFilterAndTurnEndAutoPlay(TestContext ctx)
    {
        var enemies = ctx.Combat.HittableEnemies.ToList();
        var enemyA = enemies[0];
        var enemyB = enemies[1];
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }

        // 1. No Standoff -> cannot play manually and skips turn-end autoplay
        await ctx.ClearHand();
        var spear1 = (ResonantSpear)await ctx.AddCardToHand<ResonantSpear>();
        Assert.IsTrue(!spear1.CanPlay(), "ResonantSpear must not be playable when no enemy has Standoff.");
        await ctx.AdvanceToNextPlayerTurn();
        Assert.IsTrue(enemies.All(e => e.CurrentHp == 500), "ResonantSpear must skip auto-play without Standoff.");

        // 2. Turn with exactly 4 plays (including applying Standoff) -> auto-plays ResonantSpear targeting Standoff enemy
        await ctx.ClearHand();
        var d1 = await ctx.AddCardToHand<DefendSpearGuard>();
        var d2 = await ctx.AddCardToHand<DefendSpearGuard>();
        var d3 = await ctx.AddCardToHand<DefendSpearGuard>();
        var adv = await ctx.AddCardToHand<Advance>();
        await ctx.AddCardToHand<ResonantSpear>();

        await ctx.PlayCard(d1);
        await ctx.PlayCard(d2);
        await ctx.PlayCard(d3);
        await ctx.PlayCard(adv, enemyA);
        Assert.AreEqual(4, ctx.Player.GetTurnPlayCount(), "Precondition: 4 cards played this turn.");
        var crossBefore = ctx.Player.GetCrossTurnPlayCount();

        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(500 - 35, enemyA.CurrentHp,
            "ResonantSpear auto-play with <= 4 plays must hit Standoff enemy A for 20 * 1.75 = 35.");
        Assert.AreEqual(500, enemyB.CurrentHp, "ResonantSpear must only target Standoff enemies.");
        Assert.AreEqual(crossBefore + 1, ctx.Player.GetCrossTurnPlayCount(),
            "Auto-played ResonantSpear must increment cross-turn counter.");

        // 3. Turn with 5 plays -> does NOT auto-play
        await ctx.ClearHand();
        await CreatureCmd.SetCurrentHp(enemyA, 500);
        for (var i = 0; i < 4; i++)
            await ctx.PlayCard(await ctx.AddCardToHand<DefendSpearGuard>());
        await ctx.PlayCard(await ctx.AddCardToHand<Advance>(), enemyA);
        await ctx.AddCardToHand<ResonantSpear>();
        Assert.AreEqual(5, ctx.Player.GetTurnPlayCount(), "Precondition: 5 cards played this turn.");

        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(500, enemyA.CurrentHp, "ResonantSpear must NOT auto-play when 5 cards were played.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task ComposureUsesPrePlayCountWithDexterityAndCapsAt30(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        await ctx.ClearHand();

        for (var i = 0; i < 4; i++)
            await ctx.PlayCard(await ctx.AddCardToHand<DefendSpearGuard>());

        await PowerCmd.Apply<DexterityPower>(choice, ctx.Player.Creature, 2m, ctx.Player.Creature, null);
        var blockBefore = ctx.Player.Creature.Block;

        var composure = await ctx.AddCardToHand<Composure>();
        await ctx.PlayCard(composure);
        Assert.AreEqual(blockBefore + 6, ctx.Player.Creature.Block,
            "Composure at pre-play count 4 with +2 Dexterity must gain 6 Block (not 7).");
        Assert.AreEqual(PileType.Exhaust, composure.Pile?.Type, "Unupgraded Composure must Exhaust.");

        // Upgraded Composure does NOT exhaust
        var upgComposure = await ctx.AddCardToHand<Composure>();
        CardCmd.Upgrade(upgComposure);
        await ctx.PlayCard(upgComposure);
        Assert.AreEqual(PileType.Discard, upgComposure.Pile?.Type, "Upgraded Composure must NOT Exhaust.");

        // At counter >= 30, Composure grants 0 Block even with Dexterity
        SpearGuardModel.GetTracker(ctx.Player).CrossTurnPlayCount = 30;
        var blockBefore30 = ctx.Player.Creature.Block;
        var lateComposure = await ctx.AddCardToHand<Composure>();
        await ctx.PlayCard(lateComposure);
        Assert.AreEqual(blockBefore30, ctx.Player.Creature.Block,
            "Composure at counter >= 30 must grant 0 Block even with Dexterity.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task MuscleMemoryWellPracticedAndOldTrickWork(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();

        // 1. MuscleMemory Linked trigger: +1 Plating, permanent cost -1 (upgraded -2, floor 0)
        await ctx.ClearHand();
        var platingBefore = ctx.Player.Creature.GetPowerAmount<PlatingPower>();
        var mm = await ctx.AddCardToHand<MuscleMemory>();
        var mmUpg = await ctx.AddCardToHand<MuscleMemory>();
        CardCmd.Upgrade(mmUpg);
        await ctx.PlayCard(await ctx.AddCardToHand<Leeway>());

        Assert.AreEqual(platingBefore + 2, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "Each triggered MuscleMemory must grant 1 Plating.");
        Assert.AreEqual(1, mm.EnergyCost.GetWithModifiers(CostModifiers.All),
            "Triggered unupgraded MuscleMemory must permanently reduce cost from 2 to 1.");
        Assert.AreEqual(0, mmUpg.EnergyCost.GetWithModifiers(CostModifiers.All),
            "Triggered upgraded MuscleMemory must permanently reduce cost from 2 to 0.");

        await CardPileCmd.Add(mmUpg, PileType.Hand);
        await ctx.PlayCard(mmUpg);
        Assert.AreEqual(2, ctx.Player.Creature.GetPowerAmount<StrengthPower>(),
            "Actively played upgraded MuscleMemory must grant 2 Strength.");

        // 2. WellPracticed Linked trigger draws 1 (upgraded 2), and newly drawn Linked card does NOT chain in same resolution
        await ctx.ClearHand();
        var drawCards = ctx.Player.GetDrawPile().ToList();
        if (drawCards.Count > 0)
            await CardPileCmd.Add(drawCards, PileType.Discard);

        var topLinked = ctx.Combat.CreateCard(ModelDb.Card<MuscleMemory>(), ctx.Player);
        await CardPileCmd.AddGeneratedCardToCombat(topLinked, PileType.Draw, ctx.Player, CardPilePosition.Top);
        var wp = await ctx.AddCardToHand<WellPracticed>();
        await ctx.PlayCard(await ctx.AddCardToHand<Leeway>());

        Assert.AreEqual(PileType.Hand, topLinked.Pile?.Type,
            "WellPracticed Linked trigger must draw 1 card into hand.");
        Assert.AreEqual(2, topLinked.EnergyCost.GetWithModifiers(CostModifiers.All),
            "Newly drawn Linked card must NOT trigger during the same Linked chain.");

        // Active WellPracticed grants DrawCardsNextTurnPower 3
        await CardPileCmd.Add(wp, PileType.Hand);
        await ctx.PlayCard(wp);
        Assert.AreEqual(3, ctx.Player.Creature.GetPowerAmount<DrawCardsNextTurnPower>(),
            "Active WellPracticed must grant 3 DrawCardsNextTurnPower.");

        // 3. OldTrick: empty discard pile still applies 1 Weak; non-empty returns 1 card to hand + 1 Weak
        await ctx.ClearHand();
        var discard = ctx.Player.GetDiscardPile().ToList();
        if (discard.Count > 0)
            await CardPileCmd.Add(discard, PileType.Exhaust);
        await PowerCmd.Remove<WeakPower>(ctx.Player.Creature);

        var old1 = await ctx.AddCardToHand<OldTrick>();
        await ctx.PlayCard(old1);
        Assert.AreEqual(1, ctx.Player.Creature.GetPowerAmount<WeakPower>(),
            "OldTrick with empty discard pile must still apply 1 Weak to player.");

        await CardCmd.Exhaust(choice, old1);
        var returned = await ctx.AddCardToDiscard<DefendSpearGuard>();
        var old2 = await ctx.AddCardToHand<OldTrick>();
        await ctx.PlayCard(old2);
        Assert.AreEqual(PileType.Hand, returned.Pile?.Type,
            "OldTrick must move selected card from discard pile to hand.");
        Assert.AreEqual(2, ctx.Player.Creature.GetPowerAmount<WeakPower>(),
            "OldTrick must apply 1 Weak to player even when returning a card.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task ThrowSpearWhileUnarmedConsumesOldStackAndAppliesNewStack(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        await SpearGuardCmd.ApplyUnarmed(choice, ctx.Player.Creature, 1, null);
        Assert.AreEqual(1, ctx.Player.Creature.GetPowerAmount<UnarmedPower>(),
            "Precondition: player should start with 1 Unarmed stack.");

        var throwSpear = await ctx.AddCardToHand<ThrowSpear>();
        await ctx.PlayCard(throwSpear, enemy);

        Assert.AreEqual(500 - 5, enemy.CurrentHp,
            "ThrowSpear played while already Unarmed must have base damage overridden to 5.");
        Assert.AreEqual(1, ctx.Player.Creature.GetPowerAmount<UnarmedPower>(),
            "ThrowSpear while already Unarmed must consume old stack and apply 1 new stack (total 1, not 2).");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task InOneBreathDoublesOnlyOnFirstAttackThisTurn(TestContext ctx)
    {
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        await ctx.PlayCard(await ctx.AddCardToHand<DefendSpearGuard>());
        var first = await ctx.AddCardToHand<InOneBreath>();
        await ctx.PlayCard(first, enemy);
        Assert.AreEqual(500 - 24, enemy.CurrentHp,
            "InOneBreath as first Attack (even after a Skill) must deal 12 * 2 = 24.");

        var second = await ctx.AddCardToHand<InOneBreath>();
        await ctx.PlayCard(second, enemy);
        Assert.AreEqual(500 - 36, enemy.CurrentHp,
            "Second Attack InOneBreath in the same turn must deal unboosted 12.");

        await ctx.AdvanceToNextPlayerTurn();
        await CreatureCmd.SetCurrentHp(enemy, 500);
        var upg = await ctx.AddCardToHand<InOneBreath>();
        CardCmd.Upgrade(upg);
        await ctx.PlayCard(upg, enemy);
        Assert.AreEqual(500 - 30, enemy.CurrentHp,
            "Upgraded InOneBreath as first Attack must deal 15 * 2 = 30.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task SpearDanceScalesHitCountWithStandoffTargets(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemies = ctx.Combat.HittableEnemies.ToList();
        Assert.IsTrue(enemies.Count >= 3 || enemies.Count >= 2, "Expected multi-enemy encounter.");
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }

        // 0 Standoff -> 2 hits (9 * 2 = 18)
        var d1 = await ctx.AddCardToHand<SpearDance>();
        await ctx.PlayCard(d1);
        Assert.IsTrue(enemies.All(e => e.CurrentHp == 482),
            "SpearDance with 0 Standoff enemies must hit 2 times (18).");

        // 2 Standoff enemies -> 4 hits
        foreach (var e in enemies)
            await CreatureCmd.SetCurrentHp(e, 500);

        await SpearGuardCmd.ApplyStandoff(choice, enemies[0], 2, ctx.Player.Creature, null);
        await SpearGuardCmd.ApplyStandoff(choice, enemies[1], 2, ctx.Player.Creature, null);

        var d2 = await ctx.AddCardToHand<SpearDance>();
        await ctx.PlayCard(d2);

        // floor(9 * 1.75) = 15 -> 15 * 4 = 60 on Standoff enemies
        Assert.AreEqual(500 - 60, enemies[0].CurrentHp,
            "SpearDance with 2 Standoff enemies must hit 4 times on Standoff enemy A (15 * 4 = 60).");
        Assert.AreEqual(500 - 60, enemies[1].CurrentHp,
            "SpearDance with 2 Standoff enemies must hit 4 times on Standoff enemy B (15 * 4 = 60).");
        foreach (var other in enemies.Skip(2))
        {
            Assert.AreEqual(500 - 36, other.CurrentHp,
                "SpearDance with 2 Standoff enemies must hit 4 times on non-Standoff enemy (9 * 4 = 36).");
        }
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task FullChargeDamagesBeforeStandoffAndGetsDiscounted(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        await PowerCmd.Apply<StandoffDiscountPower>(choice, ctx.Player.Creature, 1m, ctx.Player.Creature, null);
        var charge = await ctx.AddCardToHand<FullCharge>();
        Assert.AreEqual(1, charge.EnergyCost.GetWithModifiers(CostModifiers.All),
            "FullCharge (IStandoffApplierCard) must be discounted from 2 to 1 by StandoffDiscountPower.");

        await ctx.PlayCard(charge, enemy);
        Assert.AreEqual(500 - 17, enemy.CurrentHp,
            "FullCharge must deal 17 damage BEFORE applying Standoff.");
        Assert.AreEqual(3, enemy.GetStandoffAmount(),
            "FullCharge must apply 3 Standoff after dealing damage.");
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<StandoffDiscountPower>(),
            "StandoffDiscountPower must be consumed after playing FullCharge.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task InterceptingPalmAndSwiftJavelinSynergizeWithUnarmed(TestContext ctx)
    {
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        var javelin = await ctx.AddCardToHand<SwiftJavelin>();
        await ctx.PlayCard(javelin, enemy);
        Assert.AreEqual(500 - 7, enemy.CurrentHp, "SwiftJavelin must deal 7 damage.");
        Assert.AreEqual(1, ctx.Player.Creature.GetPowerAmount<UnarmedPower>(),
            "SwiftJavelin must grant 1 Unarmed.");

        var hpBeforePalm = enemy.CurrentHp;
        var palm = await ctx.AddCardToHand<InterceptingPalm>();
        await ctx.PlayCard(palm, enemy);
        Assert.AreEqual(hpBeforePalm - 20, enemy.CurrentHp,
            "InterceptingPalm (2x4) under Unarmed must deal 5x4 = 20 damage.");
        Assert.IsTrue(!ctx.Player.Creature.IsUnarmed(), "Unarmed must be consumed after InterceptingPalm.");

        await ctx.PlayCard(await ctx.AddCardToHand<SwiftJavelin>(), enemy);
        var hpBeforeUpgPalm = enemy.CurrentHp;
        var upgPalm = await ctx.AddCardToHand<InterceptingPalm>();
        CardCmd.Upgrade(upgPalm);
        await ctx.PlayCard(upgPalm, enemy);
        Assert.AreEqual(hpBeforeUpgPalm - 25, enemy.CurrentHp,
            "Upgraded InterceptingPalm (2x5) under Unarmed must deal 5x5 = 25 damage.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task ShadowlessThrustAndLongRangeStrikeUsePrePlayCounter(TestContext ctx)
    {
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        // Counter = 10 -> ShadowlessThrust gets 10 / 5 = 2 bonus steps -> 8 + 8 = 16 (upg: 8 + 12 = 20)
        SpearGuardModel.GetTracker(ctx.Player).CrossTurnPlayCount = 10;
        var s1 = await ctx.AddCardToHand<ShadowlessThrust>();
        await ctx.PlayCard(s1, enemy);
        Assert.AreEqual(500 - 16, enemy.CurrentHp,
            "ShadowlessThrust at pre-play count 10 must deal 8 + 2*4 = 16.");

        SpearGuardModel.GetTracker(ctx.Player).CrossTurnPlayCount = 10;
        await CreatureCmd.SetCurrentHp(enemy, 500);
        var s2 = await ctx.AddCardToHand<ShadowlessThrust>();
        CardCmd.Upgrade(s2);
        await ctx.PlayCard(s2, enemy);
        Assert.AreEqual(500 - 20, enemy.CurrentHp,
            "Upgraded ShadowlessThrust at pre-play count 10 must deal 8 + 2*6 = 20.");

        // LongRangeStrike: base step 8 at count 16 -> 2 DarkShacklesPower (enemy Strength -2)
        SpearGuardModel.GetTracker(ctx.Player).CrossTurnPlayCount = 16;
        var strBefore = enemy.GetPowerAmount<StrengthPower>();
        var l1 = await ctx.AddCardToHand<LongRangeStrike>();
        await ctx.PlayCard(l1, enemy);
        Assert.AreEqual(strBefore - 2, enemy.GetPowerAmount<StrengthPower>(),
            "LongRangeStrike at pre-play count 16 must apply -2 temporary Strength.");
        Assert.AreEqual(2, enemy.GetPowerAmount<DarkShacklesPower>(),
            "LongRangeStrike must apply 2 stacks of DarkShacklesPower.");

        // After enemy turn, temporary Strength loss recovers
        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(0, enemy.GetPowerAmount<DarkShacklesPower>(),
            "DarkShacklesPower must expire after enemy turn.");

        // Upgraded LongRangeStrike: step 6 at count 18 -> 3 stacks
        SpearGuardModel.GetTracker(ctx.Player).CrossTurnPlayCount = 18;
        var l2 = await ctx.AddCardToHand<LongRangeStrike>();
        CardCmd.Upgrade(l2);
        await ctx.PlayCard(l2, enemy);
        Assert.AreEqual(3, enemy.GetPowerAmount<DarkShacklesPower>(),
            "Upgraded LongRangeStrike at pre-play count 18 must apply 3 stacks of DarkShacklesPower.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task BreachFormationResolvesLinkedBeforeEndTurnAndClampsPlatingLoss(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemies = ctx.Combat.HittableEnemies.ToList();
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }

        // Part A: Active play deals 13, triggers LingeringMight (8) BEFORE ending turn
        await ctx.ClearHand();
        var turnBefore = ctx.Player.PlayerCombatState!.TurnNumber;
        var totalHpBefore = enemies.Sum(e => e.CurrentHp);
        var breach = await ctx.AddCardToHand<BreachFormation>();
        var might = await ctx.AddCardToHand<LingeringMight>();

        await ctx.PlayCard(breach, enemies[0]);

        var sw = System.Diagnostics.Stopwatch.StartNew();
        while (!CombatManager.Instance.IsOverOrEnding
               && sw.Elapsed < TimeSpan.FromSeconds(10)
               && (ctx.Player.PlayerCombatState?.TurnNumber ?? 0) <= turnBefore)
        {
            await Task.Yield();
        }
        while (!CombatManager.Instance.IsOverOrEnding
               && sw.Elapsed < TimeSpan.FromSeconds(10)
               && ctx.Player.PlayerCombatState?.Phase != MegaCrit.Sts2.Core.Combat.PlayerTurnPhase.Play)
        {
            await Task.Yield();
        }

        Assert.AreEqual(turnBefore + 1, ctx.Player.PlayerCombatState?.TurnNumber,
            "Active BreachFormation must end the turn after resolving Linked triggers.");
        Assert.AreEqual(totalHpBefore - 21, enemies.Sum(e => e.CurrentHp),
            "BreachFormation (13) must resolve Linked LingeringMight (8) before ending turn (total 21).");
        Assert.AreEqual(PileType.Discard, might.Pile?.Type,
            "LingeringMight must be discarded by Linked trigger before turn ends.");

        // Part B: Linked trigger loses 2 Plating, clamped at 0 (removed when <= 2)
        await ctx.ClearHand();
        var plating = ctx.Player.Creature.GetPower<PlatingPower>();
        if (plating != null)
            await PowerCmd.Remove(plating);
        await PowerCmd.Apply<PlatingPower>(choice, ctx.Player.Creature, 4m, ctx.Player.Creature, null);
        await ctx.AddCardToHand<BreachFormation>();
        await ctx.PlayCard(await ctx.AddCardToHand<Leeway>());
        Assert.AreEqual(2, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "Linked BreachFormation must reduce 4 Plating to 2.");

        await PowerCmd.ModifyAmount(choice, ctx.Player.Creature.GetPower<PlatingPower>()!, -1m, ctx.Player.Creature, null);
        Assert.AreEqual(1, ctx.Player.Creature.GetPowerAmount<PlatingPower>(), "Precondition: 1 Plating.");
        await ctx.AddCardToHand<BreachFormation>();
        await ctx.PlayCard(await ctx.AddCardToHand<Leeway>());
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "Linked BreachFormation must clamp 1 Plating down to 0 (never negative).");
        Assert.IsTrue(!ctx.Player.Creature.HasPower<PlatingPower>(),
            "PlatingPower must be removed when reduced to 0.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task ChargeThroughAndArmorBreakMasteryWork(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemies = ctx.Combat.HittableEnemies.ToList();
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }

        // Leave only 1 Standoff enemy alive so both random hits are guaranteed to strike it
        var primary = enemies[0];
        foreach (var extra in enemies.Skip(1))
            await CreatureCmd.Kill(extra);

        await SpearGuardCmd.ApplyStandoff(choice, primary, 2, ctx.Player.Creature, null);
        var dexBefore = ctx.Player.Creature.GetPowerAmount<DexterityPower>();
        var ct = await ctx.AddCardToHand<ChargeThrough>();
        await ctx.PlayCard(ct);
        Assert.AreEqual(dexBefore + 4, ctx.Player.Creature.GetPowerAmount<DexterityPower>(),
            "ChargeThrough hitting a Standoff enemy twice must grant +4 temporary Dexterity.");

        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(dexBefore, ctx.Player.Creature.GetPowerAmount<DexterityPower>(),
            "Temporary Dexterity from SpeedPotionPower must expire after turn.");

        // ArmorBreakMastery active + linked
        var ab1 = await ctx.AddCardToHand<ArmorBreakMastery>();
        await ctx.PlayCard(ab1, primary);
        Assert.AreEqual(3, primary.GetPowerAmount<VulnerablePower>(),
            "Active ArmorBreakMastery must apply 3 Vulnerable.");

        await ctx.ClearHand();
        var ab2 = await ctx.AddCardToHand<ArmorBreakMastery>();
        CardCmd.Upgrade(ab2);
        await ctx.PlayCard(await ctx.AddCardToHand<Leeway>());
        Assert.AreEqual(5, primary.GetPowerAmount<VulnerablePower>(),
            "Linked upgraded ArmorBreakMastery must apply +2 Vulnerable to ALL enemies.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task MaintenanceGrantsBlockAndPlating(TestContext ctx)
    {
        var startingDeck = ctx.Player.Character.StartingDeck.ToList();
        Assert.AreEqual(12, startingDeck.Count, "StartingDeck must contain 12 cards after adding Maintenance.");
        Assert.IsTrue(startingDeck.Any(c => c is Maintenance),
            "StartingDeck must include Maintenance.");

        var blockBefore = ctx.Player.Creature.Block;
        var platingBefore = ctx.Player.Creature.GetPowerAmount<PlatingPower>();
        var baseCard = await ctx.AddCardToHand<Maintenance>();
        Assert.AreEqual(1, baseCard.EnergyCost.GetWithModifiers(CostModifiers.All),
            "Base Maintenance cost should be 1.");
        await ctx.PlayCard(baseCard);
        Assert.AreEqual(blockBefore + 4, ctx.Player.Creature.Block,
            "Base Maintenance must grant 4 Block.");
        Assert.AreEqual(platingBefore + 1, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "Base Maintenance must grant 1 Plating.");

        blockBefore = ctx.Player.Creature.Block;
        platingBefore = ctx.Player.Creature.GetPowerAmount<PlatingPower>();
        var upgCard = await ctx.AddCardToHand<Maintenance>();
        CardCmd.Upgrade(upgCard);
        Assert.AreEqual(1, upgCard.EnergyCost.GetWithModifiers(CostModifiers.All),
            "Upgraded Maintenance cost should remain 1.");
        await ctx.PlayCard(upgCard);
        Assert.AreEqual(blockBefore + 4, ctx.Player.Creature.Block,
            "Upgraded Maintenance must still grant 4 Block.");
        Assert.AreEqual(platingBefore + 2, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "Upgraded Maintenance must grant 2 Plating.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task AddedHookScalesWithAliveEnemiesAndStacks(TestContext ctx)
    {
        var enemies = ctx.Combat.HittableEnemies.ToList();
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }
        foreach (var extra in enemies.Skip(2))
            await CreatureCmd.Kill(extra);

        var e0 = enemies[0];
        var e1 = enemies[1];

        var baseHook = await ctx.AddCardToHand<AddedHook>();
        Assert.AreEqual(2, baseHook.EnergyCost.GetWithModifiers(CostModifiers.All),
            "Base AddedHook cost should be 2.");
        var upgHook = await ctx.AddCardToHand<AddedHook>();
        CardCmd.Upgrade(upgHook);
        Assert.AreEqual(1, upgHook.EnergyCost.GetWithModifiers(CostModifiers.All),
            "Upgraded AddedHook cost should be 1.");

        await ctx.PlayCard(baseHook);
        Assert.AreEqual(20, ctx.Player.Creature.GetPowerAmount<AddedHookPower>(),
            "AddedHook must apply 20 AddedHookPower.");

        // 2 alive enemies => 6 * (1 + 0.2 * 2) = 8.4 -> 8
        var hpBefore = e0.CurrentHp;
        await ctx.PlayCard(await ctx.AddCardToHand<StrikeSpearGuard>(), e0);
        Assert.AreEqual(hpBefore - 8, e0.CurrentHp,
            "With 2 alive enemies, AddedHook (20%) must boost Strike from 6 to 8.");

        // Kill e1 => 1 alive enemy => 6 * (1 + 0.2 * 1) = 7.2 -> 7
        await CreatureCmd.Kill(e1);
        hpBefore = e0.CurrentHp;
        await ctx.PlayCard(await ctx.AddCardToHand<StrikeSpearGuard>(), e0);
        Assert.AreEqual(hpBefore - 7, e0.CurrentHp,
            "With 1 alive enemy, AddedHook (20%) must boost Strike from 6 to 7.");

        // 2nd copy => 40% per enemy => 6 * (1 + 0.4 * 1) = 8.4 -> 8
        await ctx.PlayCard(upgHook);
        Assert.AreEqual(40, ctx.Player.Creature.GetPowerAmount<AddedHookPower>(),
            "Second AddedHook must stack AddedHookPower to 40.");
        hpBefore = e0.CurrentHp;
        await ctx.PlayCard(await ctx.AddCardToHand<StrikeSpearGuard>(), e0);
        Assert.AreEqual(hpBefore - 8, e0.CurrentHp,
            "With 2 AddedHooks (40%) and 1 alive enemy, Strike must deal 8.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task GrudgeAppliesStandoffOnFirstEnemyDebuffOnlyWithAttackPriorityAndStacking(TestContext ctx)
    {
        var enemies = ctx.Combat.HittableEnemies.ToList();
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }
        foreach (var extra in enemies.Skip(2))
            await CreatureCmd.Kill(extra);

        var e0 = enemies[0];
        var e1 = enemies[1];

        var baseGrudge = await ctx.AddCardToHand<Grudge>();
        Assert.AreEqual(1, baseGrudge.EnergyCost.GetWithModifiers(CostModifiers.All),
            "Base Grudge cost should be 1.");
        var upgGrudge = await ctx.AddCardToHand<Grudge>();
        CardCmd.Upgrade(upgGrudge);
        Assert.AreEqual(0, upgGrudge.EnergyCost.GetWithModifiers(CostModifiers.All),
            "Upgraded Grudge cost should be 0.");

        await ctx.PlayCard(baseGrudge);
        Assert.AreEqual(1, ctx.Player.Creature.GetPowerAmount<GrudgePower>(),
            "Grudge must apply 1 GrudgePower.");

        // Self-debuff (OldTrick) must NOT trigger Grudge
        await ctx.ClearHand();
        await ctx.PlayCard(await ctx.AddCardToHand<OldTrick>());
        Assert.AreEqual(1, ctx.Player.Creature.GetPowerAmount<WeakPower>(),
            "Precondition: OldTrick applies self Weak.");
        Assert.AreEqual(0, e0.GetPowerAmount<StandoffPower>(),
            "Self-debuff must not trigger Grudge on e0.");
        Assert.AreEqual(0, e1.GetPowerAmount<StandoffPower>(),
            "Self-debuff must not trigger Grudge on e1.");

        // First enemy debuff (SpearThrust applying Standoff) triggers Grudge once (no recursion)
        await ctx.PlayCard(await ctx.AddCardToHand<SpearThrust>(), e0);
        Assert.AreEqual(2, e0.GetPowerAmount<StandoffPower>(),
            "SpearThrust (1 Standoff) must trigger Grudge once for 2 total Standoff.");

        // Second enemy debuff in the same turn must NOT trigger Grudge again
        await ctx.PlayCard(await ctx.AddCardToHand<PierceThrough>(), e1);
        Assert.AreEqual(2, e1.GetPowerAmount<VulnerablePower>(),
            "Precondition: PierceThrough applies Vulnerable.");
        Assert.AreEqual(0, e1.GetPowerAmount<StandoffPower>(),
            "Grudge must only trigger once per turn.");

        // Next turn: resets, stacks to 2, AoE debuff prioritizes attacking enemy
        await ctx.AdvanceToNextPlayerTurn();
        await ctx.PlayCard(await ctx.AddCardToHand<Grudge>());
        Assert.AreEqual(2, ctx.Player.Creature.GetPowerAmount<GrudgePower>(),
            "Second Grudge must stack GrudgePower to 2.");

        foreach (var e in enemies.Take(2))
        {
            if (e.GetPower<StandoffPower>() is { } st)
                await PowerCmd.Remove(st);
        }

        e0.Monster!.SetMoveImmediate(new MoveState("TEST_DEFEND", _ => Task.CompletedTask, new DefendIntent()), true);
        e1.Monster!.SetMoveImmediate(new MoveState("TEST_ATTACK", _ => Task.CompletedTask, new SingleAttackIntent(5)), true);

        await ctx.PlayCard(await ctx.AddCardToHand<HeavyArmor>());
        Assert.AreEqual(0, e0.GetPowerAmount<StandoffPower>(),
            "AoE Grudge trigger should skip non-attacking enemy when another enemy intends to attack.");
        // HeavyArmor applies Weak (triggering stacked Grudge for 2 Standoff on e1),
        // then extends all active Standoff by +1 turn => 3 total.
        Assert.AreEqual(3, e1.GetPowerAmount<StandoffPower>(),
            "AoE Grudge trigger must prioritize attacking enemy (2 from Grudge + 1 extended by HeavyArmor = 3).");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task YearsOnWatchGrantsUnpoweredBlockPerTriggeredLinkedCard(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemy = ctx.Combat.HittableEnemies[0];
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        var watch1 = await ctx.AddCardToHand<YearsOnWatch>();
        var watch2 = await ctx.AddCardToHand<YearsOnWatch>();
        CardCmd.Upgrade(watch2);
        await ctx.PlayCard(watch1);
        await ctx.PlayCard(watch2);
        Assert.AreEqual(5, ctx.Player.Creature.GetPowerAmount<YearsOnWatchPower>(),
            "Base (2) + upgraded (3) YearsOnWatch must stack to 5.");

        await PowerCmd.Apply<DexterityPower>(choice, ctx.Player.Creature, 4m, ctx.Player.Creature, null);

        await ctx.ClearHand();
        var blockBefore = ctx.Player.Creature.Block;
        await ctx.AddCardToHand<LingeringMight>();
        await ctx.AddCardToHand<WellPracticed>();
        var trigger = await ctx.AddCardToHand<LingeringMight>();

        await ctx.PlayCard(trigger, enemy);
        Assert.AreEqual(blockBefore + 10, ctx.Player.Creature.Block,
            "YearsOnWatch (5) with 2 triggered Linked cards must grant 10 unpowered Block (ignoring Dexterity).");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task ConcealStrengthEvaluatesAfterResonantSpearAndSeparatesThresholds(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemies = ctx.Combat.HittableEnemies.ToList();
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }
        foreach (var extra in enemies.Skip(1))
            await CreatureCmd.Kill(extra);
        var primary = enemies[0];

        // Ensure plenty of cards in draw pile across turns
        for (var i = 0; i < 25; i++)
        {
            var filler = ctx.Combat.CreateCard<DefendSpearGuard>(ctx.Player);
            await CardPileCmd.AddGeneratedCardToCombat(filler, PileType.Draw, ctx.Player);
        }

        var baseConceal = await ctx.AddCardToHand<ConcealStrength>();
        var upgConceal = await ctx.AddCardToHand<ConcealStrength>();
        CardCmd.Upgrade(upgConceal);
        await ctx.PlayCard(baseConceal);
        await ctx.PlayCard(upgConceal);
        Assert.AreEqual(2, ctx.Player.Creature.GetPowerAmount<ConcealStrengthPower>(),
            "Base ConcealStrength must apply ConcealStrengthPower (2).");
        Assert.AreEqual(2, ctx.Player.Creature.GetPowerAmount<ConcealStrengthPlusPower>(),
            "Upgraded ConcealStrength must apply ConcealStrengthPlusPower (2).");

        // Case A: 3 plays => both trigger (+4 draw next turn => 9 total in hand)
        await ctx.AdvanceToNextPlayerTurn();
        await ctx.ClearHand();
        await PlayerCmd.SetEnergy(10m, ctx.Player);
        for (var i = 0; i < 3; i++)
            await ctx.PlayCard(await ctx.AddCardToHand<DefendSpearGuard>());
        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(9, ctx.Player.GetHand().Count,
            "Ending turn with 3 plays must trigger both ConcealStrength powers (5 + 4 = 9 cards drawn).");

        // Case B: 4 plays => only upgraded (<=4) triggers (+2 draw next turn => 7 total in hand)
        await ctx.ClearHand();
        await PlayerCmd.SetEnergy(10m, ctx.Player);
        for (var i = 0; i < 4; i++)
            await ctx.PlayCard(await ctx.AddCardToHand<DefendSpearGuard>());
        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(7, ctx.Player.GetHand().Count,
            "Ending turn with 4 plays must trigger only ConcealStrength+ (5 + 2 = 7 cards drawn).");

        // Case C: 4 manual plays + ResonantSpear auto-play (=5) => neither triggers (5 total in hand)
        await SpearGuardCmd.ApplyStandoff(choice, primary, 2, ctx.Player.Creature, null);
        await ctx.ClearHand();
        await PlayerCmd.SetEnergy(10m, ctx.Player);
        await ctx.AddCardToHand<ResonantSpear>();
        for (var i = 0; i < 4; i++)
            await ctx.PlayCard(await ctx.AddCardToHand<DefendSpearGuard>());
        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(5, ctx.Player.GetHand().Count,
            "ResonantSpear auto-playing as the 5th card must prevent both ConcealStrength powers from triggering.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task StriveForPerfectionTriggersOnSecondLinkedBatchOnlyAndUpgradeRemovesEthereal(TestContext ctx)
    {
        var enemy = ctx.Combat.HittableEnemies[0];
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        var baseStrive = await ctx.AddCardToHand<StriveForPerfection>();
        Assert.IsTrue(baseStrive.Keywords.Contains(CardKeyword.Ethereal),
            "Base StriveForPerfection must be Ethereal.");
        var upgStrive = await ctx.AddCardToHand<StriveForPerfection>();
        CardCmd.Upgrade(upgStrive);
        Assert.IsTrue(!upgStrive.Keywords.Contains(CardKeyword.Ethereal),
            "Upgraded StriveForPerfection must remove Ethereal.");

        await ctx.PlayCard(baseStrive);
        await ctx.PlayCard(upgStrive);
        Assert.AreEqual(4, ctx.Player.Creature.GetPowerAmount<StriveForPerfectionPower>(),
            "Two StriveForPerfection copies must stack to 4 Energy gain.");

        await ctx.ClearHand();
        await PlayerCmd.SetEnergy(5m, ctx.Player);

        // Playing a Linked card alone does NOT count as a trigger batch
        await ctx.PlayCard(await ctx.AddCardToHand<LingeringMight>(), enemy);
        Assert.AreEqual(0, SpearGuardModel.GetLinkedTriggerCountThisTurn(ctx.Player),
            "Playing a Linked card with no other Linked cards in hand must not increment Linked trigger count.");
        Assert.AreEqual(5, ctx.Player.PlayerCombatState!.Energy, "Energy must remain 5.");

        // 1st Linked batch (triggers 2 cards at once!) must still NOT grant energy
        await ctx.AddCardToHand<LingeringMight>();
        await ctx.AddCardToHand<LingeringMight>();
        await ctx.PlayCard(await ctx.AddCardToHand<LingeringMight>(), enemy);
        Assert.AreEqual(1, SpearGuardModel.GetLinkedTriggerCountThisTurn(ctx.Player),
            "First Linked batch (even triggering 2 cards) counts as trigger #1.");
        Assert.AreEqual(5, ctx.Player.PlayerCombatState!.Energy,
            "First Linked batch must not grant Energy.");

        // 2nd Linked batch grants 4 Energy (2 copies)
        await ctx.AddCardToHand<LingeringMight>();
        await ctx.PlayCard(await ctx.AddCardToHand<LingeringMight>(), enemy);
        Assert.AreEqual(2, SpearGuardModel.GetLinkedTriggerCountThisTurn(ctx.Player),
            "Second Linked batch counts as trigger #2.");
        Assert.AreEqual(9, ctx.Player.PlayerCombatState!.Energy,
            "Second Linked batch must grant stacked StriveForPerfection Energy (5 + 4 = 9).");

        // 3rd Linked batch does NOT grant energy
        await ctx.AddCardToHand<LingeringMight>();
        await ctx.PlayCard(await ctx.AddCardToHand<LingeringMight>(), enemy);
        Assert.AreEqual(3, SpearGuardModel.GetLinkedTriggerCountThisTurn(ctx.Player),
            "Third Linked batch counts as trigger #3.");
        Assert.AreEqual(9, ctx.Player.PlayerCombatState!.Energy,
            "Third Linked batch must not grant Energy.");

        // Next turn resets trigger count
        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(0, SpearGuardModel.GetLinkedTriggerCountThisTurn(ctx.Player),
            "LinkedTriggerCountThisTurn must reset on the next turn.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task PreserveArmorAndDefaultPlatingCapEnforced(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        Assert.AreEqual(4, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "Precondition: SpearGuard starts with 4 Plating.");
        Assert.AreEqual(15, SpearGuardModel.GetPlatingCap(ctx.Player.Creature),
            "Default SpearGuard Plating cap must be 15.");

        await PowerCmd.Apply<PlatingPower>(choice, ctx.Player.Creature, 20m, ctx.Player.Creature, null);
        Assert.AreEqual(15, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "Plating must be clamped to default cap 15.");

        // Reduce to 13, then play base PreserveArmor (+3 cap -> 18, then +6 Plating -> 19 clamped to 18)
        await PowerCmd.ModifyAmount(choice, ctx.Player.Creature.GetPower<PlatingPower>()!, -2m, ctx.Player.Creature, null);
        Assert.AreEqual(13, ctx.Player.Creature.GetPowerAmount<PlatingPower>(), "Precondition: 13 Plating.");

        await ctx.PlayCard(await ctx.AddCardToHand<PreserveArmor>());
        Assert.AreEqual(3, ctx.Player.Creature.GetPowerAmount<PreserveArmorPower>(),
            "Base PreserveArmor must raise cap bonus by 3.");
        Assert.AreEqual(18, SpearGuardModel.GetPlatingCap(ctx.Player.Creature),
            "Base PreserveArmor must raise Plating cap to 18.");
        Assert.AreEqual(18, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "PreserveArmor must raise cap BEFORE granting Plating (13 + 6 -> clamped at 18, not 15).");

        // Play upgraded PreserveArmor+ (+5 cap -> 23, then +7 Plating -> 25 clamped to 23)
        var upg = await ctx.AddCardToHand<PreserveArmor>();
        CardCmd.Upgrade(upg);
        await ctx.PlayCard(upg);
        Assert.AreEqual(8, ctx.Player.Creature.GetPowerAmount<PreserveArmorPower>(),
            "Upgraded PreserveArmor must add +5 cap bonus (3 + 5 = 8).");
        Assert.AreEqual(23, SpearGuardModel.GetPlatingCap(ctx.Player.Creature),
            "Plating cap must be 23 after base + upgraded PreserveArmor.");
        Assert.AreEqual(23, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "Plating must reach new cap 23.");

        // Applying more Plating while already at cap keeps it cleanly at 23
        await PowerCmd.Apply<PlatingPower>(choice, ctx.Player.Creature, 5m, ctx.Player.Creature, null);
        Assert.AreEqual(23, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "Applying Plating at cap must keep Plating at 23.");

        // BreachFormation linked Plating loss still works normally
        await ctx.ClearHand();
        await ctx.AddCardToHand<BreachFormation>();
        await ctx.PlayCard(await ctx.AddCardToHand<Leeway>());
        Assert.AreEqual(21, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "Linked BreachFormation must reduce Plating from 23 to 21.");
    }
}
