using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Encounters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Cards.Basic;
using SpearGuard.Code.Cards.Common;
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
}
