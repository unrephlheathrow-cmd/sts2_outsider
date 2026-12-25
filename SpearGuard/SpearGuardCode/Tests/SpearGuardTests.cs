using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.Encounters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Cards.Ancient;
using SpearGuard.Code.Cards.Basic;
using SpearGuard.Code.Cards.Common;
using SpearGuard.Code.Cards.Rare;
using SpearGuard.Code.Cards.Uncommon;
using SpearGuard.Code.Character;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Core;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Keywords;
using SpearGuard.Code.Potions;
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

        var lingering = await ctx.AddCardToHand<LingeringMight>();
        var desc = lingering.GetDescriptionForPile(PileType.Hand);
        var firstLine = desc.Split('\n')[0].Trim();
        Assert.IsTrue(!firstLine.Contains("连携") && !firstLine.Contains("Linked"),
            $"Linked card must not render a redundant standalone keyword line: '{desc}'.");
        Assert.IsTrue(lingering.HoverTips.Any(t => t.Id.Contains("LINKED", StringComparison.OrdinalIgnoreCase)),
            "Linked card must still provide the Linked HoverTip when AutoKeywordPosition.None is set.");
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
    public async Task WildThrustXCostDealsRandomDamageAndAddsDazed(TestContext ctx)
    {
        var enemies = ctx.Combat.HittableEnemies.ToList();
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }

        // Base: X=2 => 2 hits of 8 = 16 total damage + 1 Dazed in Discard
        ctx.Player.PlayerCombatState!.Energy = 2;
        var totalBefore = enemies.Sum(e => e.CurrentHp);
        var wildBase = await ctx.AddCardToHand<WildThrust>();
        Assert.IsTrue(wildBase.EnergyCost.CostsX, "WildThrust must be an X-cost card.");
        await ctx.PlayCard(wildBase);
        Assert.AreEqual(16, totalBefore - enemies.Sum(e => e.CurrentHp),
            "Base WildThrust with X=2 must deal 16 total random damage.");
        Assert.AreEqual(1, ctx.Player.GetDiscardPile().OfType<Dazed>().Count(),
            "Base WildThrust must add 1 Dazed to discard pile.");

        // Upgraded: X=2 => 2 hits of 10 = 20 total damage + 1 Dazed in Discard
        ctx.Player.PlayerCombatState.Energy = 2;
        totalBefore = enemies.Sum(e => e.CurrentHp);
        var wildUpg = await ctx.AddCardToHand<WildThrust>();
        CardCmd.Upgrade(wildUpg);
        await ctx.PlayCard(wildUpg);
        Assert.AreEqual(20, totalBefore - enemies.Sum(e => e.CurrentHp),
            "Upgraded WildThrust with X=2 must deal 20 total random damage.");
        Assert.AreEqual(2, ctx.Player.GetDiscardPile().OfType<Dazed>().Count(),
            "Upgraded WildThrust must add another Dazed to discard pile.");

        // X=0 => 0 damage, still adds 1 Dazed
        ctx.Player.PlayerCombatState.Energy = 0;
        totalBefore = enemies.Sum(e => e.CurrentHp);
        var wildZero = await ctx.AddCardToHand<WildThrust>();
        await ctx.PlayCard(wildZero);
        Assert.AreEqual(0, totalBefore - enemies.Sum(e => e.CurrentHp),
            "WildThrust with X=0 must deal 0 damage.");
        Assert.AreEqual(3, ctx.Player.GetDiscardPile().OfType<Dazed>().Count(),
            "WildThrust with X=0 must still add 1 Dazed to discard pile.");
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

        // Part B: Linked trigger shuffles 1 Wound into draw pile
        await ctx.ClearHand();
        var drawPile = PileType.Draw.GetPile(ctx.Player);
        var woundsBefore = drawPile.Cards.Count(c => c is Wound);
        await ctx.AddCardToHand<BreachFormation>();
        await ctx.PlayCard(await ctx.AddCardToHand<Leeway>());
        Assert.AreEqual(woundsBefore + 1, drawPile.Cards.Count(c => c is Wound),
            "Linked BreachFormation must add 1 Wound into the draw pile.");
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

        // Modifying Plating downward still works normally after cap increase
        await PowerCmd.ModifyAmount(choice, ctx.Player.Creature.GetPower<PlatingPower>()!, -2m, ctx.Player.Creature, null);
        Assert.AreEqual(21, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "Reducing Plating from 23 by 2 must result in 21.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task ReachAdvantageAndUnifiedStrikeScaleCorrectly(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemy = ctx.Combat.HittableEnemies[0];
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        // ReachAdvantage: 22->26 base, +25% per 3 Plating
        var plating = ctx.Player.Creature.GetPower<PlatingPower>();
        if (plating != null)
            await PowerCmd.Remove(plating);
        await PowerCmd.Apply<PlatingPower>(choice, ctx.Player.Creature, 6m, ctx.Player.Creature, null);

        var reach = await ctx.AddCardToHand<ReachAdvantage>();
        var hpBefore = enemy.CurrentHp;
        await ctx.PlayCard(reach, enemy);
        // 6 Plating => 2 steps => 22 * 1.5 = 33
        Assert.AreEqual(hpBefore - 33, enemy.CurrentHp,
            "ReachAdvantage with 6 Plating (+50%) must deal 33 damage.");

        var reachUpg = await ctx.AddCardToHand<ReachAdvantage>();
        CardCmd.Upgrade(reachUpg);
        hpBefore = enemy.CurrentHp;
        await ctx.PlayCard(reachUpg, enemy);
        // 26 * 1.5 = 39
        Assert.AreEqual(hpBefore - 39, enemy.CurrentHp,
            "Upgraded ReachAdvantage with 6 Plating (+50%) must deal 39 damage.");

        // UnifiedStrike: Strike tag, 9 base + 4->6 per Linked card triggered this combat
        var unified = await ctx.AddCardToHand<UnifiedStrike>();
        Assert.IsTrue(unified.Tags.Contains(CardTag.Strike),
            "UnifiedStrike must have CardTag.Strike.");

        await ctx.ClearHand();
        await ctx.AddCardToHand<LingeringMight>();
        await ctx.AddCardToHand<WellPracticed>();
        await ctx.PlayCard(await ctx.AddCardToHand<LingeringMight>(), enemy);
        Assert.AreEqual(2, SpearGuardModel.GetTotalLinkedCardsTriggeredInCombat(ctx.Player),
            "Precondition: 2 Linked cards triggered in combat.");

        await ctx.AdvanceToNextPlayerTurn();
        await ctx.AddCardToHand<LingeringMight>();
        await ctx.PlayCard(await ctx.AddCardToHand<Leeway>());
        Assert.AreEqual(3, SpearGuardModel.GetTotalLinkedCardsTriggeredInCombat(ctx.Player),
            "TotalLinkedCardsTriggeredInCombat must persist across turns (2 + 1 = 3).");

        var unifiedBase = await ctx.AddCardToHand<UnifiedStrike>();
        hpBefore = enemy.CurrentHp;
        await ctx.PlayCard(unifiedBase, enemy);
        Assert.AreEqual(hpBefore - (9 + 3 * 4), enemy.CurrentHp,
            "Base UnifiedStrike with 3 triggered Linked cards must deal 21 damage.");

        var unifiedUpg = await ctx.AddCardToHand<UnifiedStrike>();
        CardCmd.Upgrade(unifiedUpg);
        hpBefore = enemy.CurrentHp;
        await ctx.PlayCard(unifiedUpg, enemy);
        Assert.AreEqual(hpBefore - (9 + 3 * 6), enemy.CurrentHp,
            "Upgraded UnifiedStrike with 3 triggered Linked cards must deal 27 damage.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task FaceMeDisregardAndVanguardWork(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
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

        // FaceMe: Exhaust removed on upgrade, IStandoffApplierCard discounted by ShaftSweep
        var fmBase = await ctx.AddCardToHand<FaceMe>();
        Assert.IsTrue(fmBase.Keywords.Contains(CardKeyword.Exhaust),
            "Base FaceMe must have Exhaust.");
        var fmUpg = await ctx.AddCardToHand<FaceMe>();
        CardCmd.Upgrade(fmUpg);
        Assert.IsTrue(!fmUpg.Keywords.Contains(CardKeyword.Exhaust),
            "Upgraded FaceMe must remove Exhaust.");

        await ctx.PlayCard(await ctx.AddCardToHand<ShaftSweep>());
        Assert.AreEqual(0, fmBase.EnergyCost.GetWithModifiers(CostModifiers.All),
            "FaceMe must be discounted by ShaftSweep.");
        await ctx.PlayCard(fmBase, e0);
        Assert.AreEqual(2, e0.GetPowerAmount<StandoffPower>(), "FaceMe must apply 2 Standoff.");
        Assert.AreEqual(2, e0.GetPowerAmount<WeakPower>(), "FaceMe must apply 2 Weak.");

        // Disregard: 5->7 Block x2 (Dex applies twice), removes Standoff ONLY from attacking enemies
        await SpearGuardCmd.ApplyStandoff(choice, e1, 2, ctx.Player.Creature, null);
        e0.Monster!.SetMoveImmediate(new MoveState("TEST_DEF", _ => Task.CompletedTask, new DefendIntent()), true);
        e1.Monster!.SetMoveImmediate(new MoveState("TEST_ATK", _ => Task.CompletedTask, new SingleAttackIntent(5)), true);
        await PowerCmd.Apply<DexterityPower>(choice, ctx.Player.Creature, 2m, ctx.Player.Creature, null);
        var blockBefore = ctx.Player.Creature.Block;
        await ctx.PlayCard(await ctx.AddCardToHand<Disregard>());
        Assert.AreEqual(blockBefore + 14, ctx.Player.Creature.Block,
            "Disregard with +2 Dex must gain (5+2)*2 = 14 Block.");
        Assert.AreEqual(2, e0.GetPowerAmount<StandoffPower>(),
            "Disregard must keep Standoff on non-attacking enemy.");
        Assert.AreEqual(0, e1.GetPowerAmount<StandoffPower>(),
            "Disregard must remove Standoff from attacking enemy.");

        var disregardUpg = await ctx.AddCardToHand<Disregard>();
        CardCmd.Upgrade(disregardUpg);
        blockBefore = ctx.Player.Creature.Block;
        await ctx.PlayCard(disregardUpg);
        Assert.AreEqual(blockBefore + 18, ctx.Player.Creature.Block,
            "Upgraded Disregard with +2 Dex must gain (7+2)*2 = 18 Block.");

        // Vanguard: Innate, draws 2->3, grants 1 Plating
        var vanguard = await ctx.AddCardToHand<Vanguard>();
        Assert.IsTrue(vanguard.Keywords.Contains(CardKeyword.Innate),
            "Vanguard must be Innate.");
        for (var i = 0; i < 6; i++)
            await CardPileCmd.AddGeneratedCardToCombat(ctx.Combat.CreateCard<DefendSpearGuard>(ctx.Player), PileType.Draw, ctx.Player);
        await ctx.ClearHand();
        var platingBefore = ctx.Player.Creature.GetPowerAmount<PlatingPower>();
        var vBase = await ctx.AddCardToHand<Vanguard>();
        await ctx.PlayCard(vBase);
        Assert.AreEqual(2, ctx.Player.GetHand().Count, "Base Vanguard must draw 2 cards.");
        Assert.AreEqual(platingBefore + 1, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "Vanguard must grant 1 Plating.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task IdentifyValiantAndRespiteWork(TestContext ctx)
    {
        var enemy = ctx.Combat.HittableEnemies[0];
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        // Identify base: random Linked card from draw pile
        await ctx.ClearHand();
        var drawPile = PileType.Draw.GetPile(ctx.Player);
        foreach (var existing in drawPile.Cards.ToList())
            await CardCmd.Exhaust(new BlockingPlayerChoiceContext(), existing);
        var linkedInDraw = ctx.Combat.CreateCard<LingeringMight>(ctx.Player);
        await CardPileCmd.AddGeneratedCardToCombat(linkedInDraw, PileType.Draw, ctx.Player);
        await CardPileCmd.AddGeneratedCardToCombat(ctx.Combat.CreateCard<DefendSpearGuard>(ctx.Player), PileType.Draw, ctx.Player);

        await ctx.PlayCard(await ctx.AddCardToHand<Identify>());
        Assert.AreEqual(PileType.Hand, linkedInDraw.Pile?.Type,
            "Base Identify must pull a random Linked card from draw pile into hand.");

        // Identify upgraded: choose Linked card from draw pile
        await ctx.ClearHand();
        var linkedInDraw2 = ctx.Combat.CreateCard<Leeway>(ctx.Player);
        await CardPileCmd.AddGeneratedCardToCombat(linkedInDraw2, PileType.Draw, ctx.Player);
        var idUpg = await ctx.AddCardToHand<Identify>();
        CardCmd.Upgrade(idUpg);
        await ctx.PlayCard(idUpg);
        Assert.AreEqual(PileType.Hand, linkedInDraw2.Pile?.Type,
            "Upgraded Identify must let player choose a Linked card from draw pile into hand.");

        // Valiant: 13->15 Block, Linked exhausts 1 chosen card from draw pile
        await ctx.ClearHand();
        var drawCountBefore = drawPile.Cards.Count;
        var exhaustBefore = PileType.Exhaust.GetPile(ctx.Player).Cards.Count;
        var valiant = await ctx.AddCardToHand<Valiant>();
        await ctx.PlayCard(await ctx.AddCardToHand<Leeway>());
        Assert.AreEqual(drawCountBefore - 1, drawPile.Cards.Count,
            "Linked Valiant must remove 1 card from draw pile.");
        Assert.AreEqual(exhaustBefore + 1, PileType.Exhaust.GetPile(ctx.Player).Cards.Count,
            "Linked Valiant must exhaust the chosen draw-pile card.");

        var blockBefore = ctx.Player.Creature.Block;
        await ctx.PlayCard(await ctx.AddCardToHand<Valiant>());
        Assert.AreEqual(blockBefore + 13, ctx.Player.Creature.Block, "Base Valiant must grant 13 Block.");
        var valiantUpg = await ctx.AddCardToHand<Valiant>();
        CardCmd.Upgrade(valiantUpg);
        blockBefore = ctx.Player.Creature.Block;
        await ctx.PlayCard(valiantUpg);
        Assert.AreEqual(blockBefore + 15, ctx.Player.Creature.Block, "Upgraded Valiant must grant 15 Block.");
        Assert.IsTrue(valiant.Pile?.Type == PileType.Discard, "Linked Valiant should discard itself.");

        // Respite: active gains 2->3 Energy and exhausts; Linked gains 1 Energy and discards
        await ctx.ClearHand();
        await PlayerCmd.SetEnergy(1m, ctx.Player);
        var respiteActive = await ctx.AddCardToHand<Respite>();
        await ctx.PlayCard(respiteActive);
        Assert.AreEqual(3, ctx.Player.PlayerCombatState!.Energy, "Base Respite must grant 2 Energy.");
        Assert.AreEqual(PileType.Exhaust, respiteActive.Pile?.Type, "Active Respite must Exhaust.");

        await PlayerCmd.SetEnergy(1m, ctx.Player);
        var respiteUpg = await ctx.AddCardToHand<Respite>();
        CardCmd.Upgrade(respiteUpg);
        await ctx.PlayCard(respiteUpg);
        Assert.AreEqual(4, ctx.Player.PlayerCombatState!.Energy, "Upgraded Respite must grant 3 Energy.");

        await PlayerCmd.SetEnergy(2m, ctx.Player);
        var respiteLinked = await ctx.AddCardToHand<Respite>();
        await ctx.PlayCard(await ctx.AddCardToHand<LingeringMight>(), enemy);
        Assert.AreEqual(3, ctx.Player.PlayerCombatState!.Energy, "Linked Respite must grant 1 Energy.");
        Assert.AreEqual(PileType.Discard, respiteLinked.Pile?.Type,
            "Linked Respite must discard (not Exhaust) when triggered via Linked.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task GleamingAndRememberYouReactToEnemyAttacks(TestContext ctx)
    {
        var enemies = ctx.Combat.HittableEnemies.ToList();
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }
        var e0 = enemies[0];
        var e1 = enemies[1];

        for (var i = 0; i < 15; i++)
            await CardPileCmd.AddGeneratedCardToCombat(ctx.Combat.CreateCard<DefendSpearGuard>(ctx.Player), PileType.Draw, ctx.Player);

        // Gleaming: 2-hit blocked attack => +2 extra draw next turn, power expires
        // RememberYou: AoE Vulnerable 1->2, applies 1 Standoff (deduped!) to e0 only
        await ctx.ClearHand();
        await ctx.PlayCard(await ctx.AddCardToHand<Gleaming>());
        await ctx.PlayCard(await ctx.AddCardToHand<RememberYou>());
        Assert.AreEqual(1, e0.GetPowerAmount<VulnerablePower>(), "RememberYou must apply Vulnerable to e0.");
        Assert.AreEqual(1, e1.GetPowerAmount<VulnerablePower>(), "RememberYou must apply Vulnerable to e1.");
        Assert.AreEqual(1, ctx.Player.Creature.GetPowerAmount<GleamingPower>(), "GleamingPower active.");
        Assert.AreEqual(1, ctx.Player.Creature.GetPowerAmount<RememberYouPower>(), "RememberYouPower active.");

        var atkState = new MoveState(
            "TEST_MULTI_ATK",
            async _ => await DamageCmd.Attack(3m).FromMonster(e0.Monster!).WithHitCount(2).Execute(new BlockingPlayerChoiceContext()),
            new MultiAttackIntent(3, 2));
        atkState.FollowUpState = e0.Monster!.NextMove;
        e0.Monster!.SetMoveImmediate(atkState, true);

        foreach (var other in enemies.Skip(1))
        {
            var defState = new MoveState("TEST_DEF", _ => Task.CompletedTask, new DefendIntent());
            defState.FollowUpState = other.Monster!.NextMove;
            other.Monster!.SetMoveImmediate(defState, true);
        }

        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(7, ctx.Player.GetHand().Count,
            "Gleaming after 2 blocked hits must draw 5 + 2 = 7 cards next turn.");
        Assert.IsTrue(!ctx.Player.Creature.HasPower<GleamingPower>(),
            "GleamingPower must expire after enemy turn.");
        Assert.AreEqual(1, e0.GetPowerAmount<StandoffPower>(),
            "RememberYou must apply exactly 1 Standoff (deduplicated across 2 hits) to attacking enemy.");
        Assert.AreEqual(0, e1.GetPowerAmount<StandoffPower>(),
            "RememberYou must not apply Standoff to non-attacking enemy.");
        Assert.IsTrue(!ctx.Player.Creature.HasPower<RememberYouPower>(),
            "RememberYouPower must be removed after triggering.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task SpearParryChecksPostWeakTotalDamageAndAppliesDebilitate(TestContext ctx)
    {
        var enemies = ctx.Combat.HittableEnemies.ToList();
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }
        var e0 = enemies[0];
        var e1 = enemies[1];

        // Non-attacking enemy: Weak only, no Debilitate
        e0.Monster!.SetMoveImmediate(new MoveState("TEST_DEF", _ => Task.CompletedTask, new DefendIntent()), true);
        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, 50);
        await ctx.PlayCard(await ctx.AddCardToHand<SpearParry>(), e0);
        Assert.AreEqual(2, e0.GetPowerAmount<WeakPower>(), "SpearParry must apply 2 Weak.");
        Assert.AreEqual(0, e0.GetPowerAmount<DebilitatePower>(),
            "SpearParry must not apply Debilitate to a non-attacking enemy.");

        // Attacking enemy: 6x2 (12 pre-Weak -> after Weak floor(6*0.75)*2 = 8 total)
        e1.Monster!.SetMoveImmediate(new MoveState("TEST_MULTI", _ => Task.CompletedTask, new MultiAttackIntent(6, 2)), true);
        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, -SpearGuardModel.GetCrossTurnPlayCount(ctx.Player) + 7);
        await ctx.PlayCard(await ctx.AddCardToHand<SpearParry>(), e1);
        Assert.AreEqual(0, e1.GetPowerAmount<DebilitatePower>(),
            "With pre-play counter 7 <= post-Weak total damage 8, SpearParry must not apply Debilitate.");

        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, -SpearGuardModel.GetCrossTurnPlayCount(ctx.Player) + 9);
        var parryUpg = await ctx.AddCardToHand<SpearParry>();
        CardCmd.Upgrade(parryUpg);
        await ctx.PlayCard(parryUpg, e1);
        Assert.AreEqual(5, e1.GetPowerAmount<WeakPower>(), "Upgraded SpearParry must apply +3 Weak (2+3=5).");
        Assert.AreEqual(1, e1.GetPowerAmount<DebilitatePower>(),
            "With pre-play counter 9 > post-Weak total damage 8, SpearParry must apply 1 Debilitate.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task CountermeasureInterlaceAndLightArmorWork(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemy = ctx.Combat.HittableEnemies[0];
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        // Countermeasure: 2 Plating + 3->4 Thorns
        var pBefore = ctx.Player.Creature.GetPowerAmount<PlatingPower>();
        await ctx.PlayCard(await ctx.AddCardToHand<Countermeasure>());
        Assert.AreEqual(pBefore + 2, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "Countermeasure must grant 2 Plating.");
        Assert.AreEqual(3, ctx.Player.Creature.GetPowerAmount<ThornsPower>(),
            "Base Countermeasure must grant 3 Thorns.");
        var cmUpg = await ctx.AddCardToHand<Countermeasure>();
        CardCmd.Upgrade(cmUpg);
        await ctx.PlayCard(cmUpg);
        Assert.AreEqual(7, ctx.Player.Creature.GetPowerAmount<ThornsPower>(),
            "Upgraded Countermeasure must grant +4 Thorns (3+4=7).");

        // Interlace: Exhaust removed on upgrade, refuses already-Linked cards, grants Linked + draw 2
        var intBase = await ctx.AddCardToHand<Interlace>();
        Assert.IsTrue(intBase.Keywords.Contains(CardKeyword.Exhaust), "Base Interlace must have Exhaust.");
        var intUpg = await ctx.AddCardToHand<Interlace>();
        CardCmd.Upgrade(intUpg);
        Assert.IsTrue(!intUpg.Keywords.Contains(CardKeyword.Exhaust), "Upgraded Interlace must remove Exhaust.");

        await ctx.ClearHand();
        var alreadyLinked = await ctx.AddCardToHand<LingeringMight>();
        var targetCard = await ctx.AddCardToHand<DefendSpearGuard>();
        await ctx.PlayCard(intBase);
        Assert.IsTrue(targetCard.Keywords.Contains(SpearGuardKeywords.Linked),
            "Interlace must grant Linked to the non-Linked card (skipping already-Linked card).");
        Assert.AreEqual(0, SpearGuardModel.GetGrantedLinkedDraw(alreadyLinked),
            "Interlace must not target an already-Linked card.");
        Assert.AreEqual(2, SpearGuardModel.GetGrantedLinkedDraw(targetCard),
            "Interlace must set granted Linked draw to 2.");
        Assert.IsTrue(targetCard.GetDescriptionForPile(PileType.Hand).Contains("2"),
            "Description patch must append granted Linked draw text.");

        for (var i = 0; i < 4; i++)
            await CardPileCmd.AddGeneratedCardToCombat(ctx.Combat.CreateCard<DefendSpearGuard>(ctx.Player), PileType.Draw, ctx.Player);
        await ctx.ClearHand();
        await CardPileCmd.Add(targetCard, PileType.Hand);
        await ctx.PlayCard(await ctx.AddCardToHand<LingeringMight>(), enemy);
        Assert.AreEqual(2, ctx.Player.GetHand().Count,
            "Triggering the Interlaced card via Linked must draw 2 cards.");

        // LightArmor: requires sufficient counter (4->3) AND Plating (1); stacks +50% additively for this turn
        await ctx.AdvanceToNextPlayerTurn();
        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, -SpearGuardModel.GetCrossTurnPlayCount(ctx.Player) + 2);
        await ctx.PlayCard(await ctx.AddCardToHand<LightArmor>());
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<LightArmorPower>(),
            "LightArmor must do nothing when counter < 4.");

        var curPlating = ctx.Player.Creature.GetPower<PlatingPower>();
        if (curPlating != null) await PowerCmd.Remove(curPlating);
        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, 10);
        await ctx.PlayCard(await ctx.AddCardToHand<LightArmor>());
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<LightArmorPower>(),
            "LightArmor must do nothing when Plating < 1.");

        await PowerCmd.Apply<PlatingPower>(choice, ctx.Player.Creature, 3m, ctx.Player.Creature, null);
        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, -SpearGuardModel.GetCrossTurnPlayCount(ctx.Player) + 10);
        await ctx.PlayCard(await ctx.AddCardToHand<LightArmor>());
        Assert.AreEqual(7, SpearGuardModel.GetCrossTurnPlayCount(ctx.Player),
            "Base LightArmor deducts 4 from pre-play counter 10 (+1 from playing = 11 -> 10-4+1=7).");
        Assert.AreEqual(2, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "LightArmor must deduct 1 Plating.");
        var laUpg = await ctx.AddCardToHand<LightArmor>();
        CardCmd.Upgrade(laUpg);
        await ctx.PlayCard(laUpg);
        Assert.AreEqual(100, ctx.Player.Creature.GetPowerAmount<LightArmorPower>(),
            "Two LightArmor copies must stack to +100% damage.");
        var hpBefore = enemy.CurrentHp;
        await ctx.PlayCard(await ctx.AddCardToHand<StrikeSpearGuard>(), enemy);
        Assert.AreEqual(hpBefore - 12, enemy.CurrentHp,
            "With +100% LightArmor, Strike (6) must deal 12 damage.");
        await ctx.AdvanceToNextPlayerTurn();
        Assert.IsTrue(!ctx.Player.Creature.HasPower<LightArmorPower>(),
            "LightArmorPower must expire at player turn end.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task AmbushAndGiftRefusedWork(TestContext ctx)
    {
        var enemies = ctx.Combat.HittableEnemies.ToList();
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }

        // Ambush: 3->2C, -2 cost at positive multiples of 10 only, 3 Standoff + 3 Vuln + 3 Weak total
        var ambBase = await ctx.AddCardToHand<Ambush>();
        var ambUpg = await ctx.AddCardToHand<Ambush>();
        CardCmd.Upgrade(ambUpg);
        Assert.AreEqual(3, ambBase.EnergyCost.GetWithModifiers(CostModifiers.All),
            "At counter 0, base Ambush must cost 3 (0 is not a multiple).");
        Assert.AreEqual(2, ambUpg.EnergyCost.GetWithModifiers(CostModifiers.All),
            "At counter 0, upgraded Ambush must cost 2.");

        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, 10);
        Assert.AreEqual(1, ambBase.EnergyCost.GetWithModifiers(CostModifiers.All),
            "At counter 10, base Ambush must cost 1.");
        Assert.AreEqual(0, ambUpg.EnergyCost.GetWithModifiers(CostModifiers.All),
            "At counter 10, upgraded Ambush must cost 0.");

        await ctx.PlayCard(ambBase);
        Assert.AreEqual(3, enemies.Sum(e => e.GetPowerAmount<StandoffPower>()),
            "Ambush must apply 3 total Standoff.");
        Assert.AreEqual(3, enemies.Sum(e => e.GetPowerAmount<VulnerablePower>()),
            "Ambush must apply 3 total Vulnerable.");
        Assert.AreEqual(3, enemies.Sum(e => e.GetPowerAmount<WeakPower>()),
            "Ambush must apply 3 total Weak.");

        // GiftRefused: turn-end self Weak (3->2) when in hand; Linked draws 3; active play avoids Weak
        for (var i = 0; i < 6; i++)
            await CardPileCmd.AddGeneratedCardToCombat(ctx.Combat.CreateCard<DefendSpearGuard>(ctx.Player), PileType.Draw, ctx.Player);
        await ctx.ClearHand();
        await ctx.AddCardToHand<GiftRefused>();
        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(3, ctx.Player.Creature.GetPowerAmount<WeakPower>(),
            "GiftRefused left in hand at turn end must apply 3 Weak.");

        // Upgraded GiftRefused left in hand applies 2 Weak while existing 3 Weak ticks down to 2 (2+2=4)
        var weakBefore = ctx.Player.Creature.GetPowerAmount<WeakPower>();
        await ctx.ClearHand();
        var giftUpg = await ctx.AddCardToHand<GiftRefused>();
        CardCmd.Upgrade(giftUpg);
        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(weakBefore - 1 + 2, ctx.Player.Creature.GetPowerAmount<WeakPower>(),
            "Upgraded GiftRefused left in hand at turn end must add 2 Weak (existing 3 ticks down to 2 => 4).");

        // Linked GiftRefused draws 3 cards and does NOT leave it in hand at turn end
        await ctx.ClearHand();
        var giftLinked = await ctx.AddCardToHand<GiftRefused>();
        await ctx.PlayCard(await ctx.AddCardToHand<Leeway>());
        Assert.AreEqual(3, ctx.Player.GetHand().Count,
            "Linked GiftRefused must draw 3 cards.");
        Assert.AreEqual(PileType.Discard, giftLinked.Pile?.Type,
            "Linked GiftRefused must discard itself.");

        // Active 3C play avoids self Weak (existing 4 Weak ticks down to 3)
        weakBefore = ctx.Player.Creature.GetPowerAmount<WeakPower>();
        await ctx.ClearHand();
        await ctx.PlayCard(await ctx.AddCardToHand<GiftRefused>());
        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(weakBefore - 1, ctx.Player.Creature.GetPowerAmount<WeakPower>(),
            "Actively playing GiftRefused must avoid its turn-end Weak penalty (existing 4 ticks down to 3).");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task CounterReconDecisiveBlowAndFixedSalaryWork(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemies = ctx.Combat.HittableEnemies.ToList();
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }
        var e0 = enemies[0];
        var e1 = enemies[1];

        // CounterRecon: upgrade adds Innate, lowers non-Standoff enemy attack multiplier from 1.75 to 1.25
        var crBase = await ctx.AddCardToHand<CounterRecon>();
        Assert.IsTrue(!crBase.Keywords.Contains(CardKeyword.Innate), "Base CounterRecon is not Innate.");
        var crUpg = await ctx.AddCardToHand<CounterRecon>();
        CardCmd.Upgrade(crUpg);
        Assert.IsTrue(crUpg.Keywords.Contains(CardKeyword.Innate), "Upgraded CounterRecon must be Innate.");

        await SpearGuardCmd.ApplyStandoff(choice, e0, 2, ctx.Player.Creature, null);
        var dmgBefore = Hook.ModifyDamage(ctx.Player.RunState, ctx.Combat, ctx.Player.Creature, e1, 10m, ValueProp.Move, null, null, ModifyDamageHookType.All, CardPreviewMode.None, out _);
        Assert.AreEqual(17.5m, dmgBefore, "Without CounterRecon, non-Standoff enemy deals 1.75x damage.");

        await ctx.PlayCard(crBase);
        var dmgAfter = Hook.ModifyDamage(ctx.Player.RunState, ctx.Combat, ctx.Player.Creature, e1, 10m, ValueProp.Move, null, null, ModifyDamageHookType.All, CardPreviewMode.None, out _);
        Assert.AreEqual(12.5m, dmgAfter, "With CounterRecon, non-Standoff enemy deals 1.25x damage.");

        // DecisiveBlow: upgrade adds Retain, +50% Attack damage ONLY at positive multiples of 5 (pre-play)
        var dbBase = await ctx.AddCardToHand<DecisiveBlow>();
        Assert.IsTrue(!dbBase.Keywords.Contains(CardKeyword.Retain), "Base DecisiveBlow is not Retain.");
        var dbUpg = await ctx.AddCardToHand<DecisiveBlow>();
        CardCmd.Upgrade(dbUpg);
        Assert.IsTrue(dbUpg.Keywords.Contains(CardKeyword.Retain), "Upgraded DecisiveBlow must be Retain.");

        await ctx.PlayCard(dbBase);
        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, -SpearGuardModel.GetCrossTurnPlayCount(ctx.Player) + 4);
        var hpBefore = e1.CurrentHp;
        await ctx.PlayCard(await ctx.AddCardToHand<StrikeSpearGuard>(), e1);
        Assert.AreEqual(hpBefore - 6, e1.CurrentHp,
            "At pre-play counter 4, DecisiveBlow must not boost Strike (6).");

        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, -SpearGuardModel.GetCrossTurnPlayCount(ctx.Player) + 5);
        hpBefore = e1.CurrentHp;
        await ctx.PlayCard(await ctx.AddCardToHand<StrikeSpearGuard>(), e1);
        Assert.AreEqual(hpBefore - 9, e1.CurrentHp,
            "At pre-play counter 5, DecisiveBlow must boost Strike from 6 to 9.");

        // FixedSalary: 5->4 counter reduction (clamped to 0) and STILL grants +1 Energy at turn start
        await ctx.PlayCard(await ctx.AddCardToHand<FixedSalary>());
        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, -SpearGuardModel.GetCrossTurnPlayCount(ctx.Player) + 2);
        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(0, SpearGuardModel.GetCrossTurnPlayCount(ctx.Player),
            "FixedSalary must clamp counter 2 - 5 to 0.");
        Assert.AreEqual(4, ctx.Player.PlayerCombatState!.Energy,
            "FixedSalary must still grant +1 Energy (3 + 1 = 4) even when counter < 5.");

        var fsUpg = await ctx.AddCardToHand<FixedSalary>();
        CardCmd.Upgrade(fsUpg);
        await ctx.PlayCard(fsUpg);
        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, -SpearGuardModel.GetCrossTurnPlayCount(ctx.Player) + 12);
        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(3, SpearGuardModel.GetCrossTurnPlayCount(ctx.Player),
            "Base FixedSalary (-5) + Upgraded FixedSalary+ (-4) must reduce 12 to 3.");
        Assert.AreEqual(5, ctx.Player.PlayerCombatState!.Energy,
            "Base + Upgraded FixedSalary must grant +2 Energy (3 + 2 = 5).");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task SteelFormAndMeetTheFoeResolveAfterAllBlockAndSplitVsAoE(TestContext ctx)
    {
        var enemies = ctx.Combat.HittableEnemies.ToList();
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
            var defState = new MoveState("TEST_DEF", _ => Task.CompletedTask, new DefendIntent());
            defState.FollowUpState = e.Monster!.NextMove;
            e.Monster!.SetMoveImmediate(defState, true);
        }

        // Base SteelForm (+10 Plating => 14 total) + MeetTheFoe (+10 Block at <=4 plays) => 24 Block split
        await ctx.ClearHand();
        await ctx.PlayCard(await ctx.AddCardToHand<SteelForm>());
        await ctx.PlayCard(await ctx.AddCardToHand<MeetTheFoe>());
        var hpBefore = enemies.Sum(e => e.CurrentHp);
        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(24, hpBefore - enemies.Sum(e => e.CurrentHp),
            "Base SteelForm must split total end-of-turn Block (14 Plating + 10 MeetTheFoe = 24) among enemies.");
        var baseShare = 24 / enemies.Count;
        foreach (var e in enemies)
        {
            var dmg = 500 - e.CurrentHp;
            Assert.IsTrue(dmg == baseShare || dmg == baseShare + 1,
                $"Each enemy must take an even share ({baseShare} or {baseShare + 1}), got {dmg}.");
        }

        // Upgraded SteelForm+ hits EVERY enemy for full Block; TurnPlayCount > 4 skips MeetTheFoe
        var baseForm = ctx.Player.Creature.GetPower<SteelFormPower>();
        if (baseForm != null) await PowerCmd.Remove(baseForm);
        foreach (var e in enemies)
            await CreatureCmd.SetCurrentHp(e, 500);

        await ctx.ClearHand();
        await PlayerCmd.SetEnergy(10m, ctx.Player);
        var sfUpg = await ctx.AddCardToHand<SteelForm>();
        CardCmd.Upgrade(sfUpg);
        await ctx.PlayCard(sfUpg); // capped at 15 Plating
        for (var i = 0; i < 4; i++)
            await ctx.PlayCard(await ctx.AddCardToHand<DefendSpearGuard>()); // total plays = 5 (>4 => MeetTheFoe skipped)
        // 15 Plating + 20 Defends = 35 Block (no +10 from MeetTheFoe)
        await ctx.AdvanceToNextPlayerTurn();
        foreach (var e in enemies)
        {
            Assert.AreEqual(500 - 35, e.CurrentHp,
                "SteelForm+ must deal full Block (35, MeetTheFoe skipped at 5 plays) to EVERY enemy.");
        }
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task WeaponMasterAlignedResponseAndGradualProgressWork(TestContext ctx)
    {
        var enemies = ctx.Combat.HittableEnemies.ToList();
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
            var defState = new MoveState("TEST_DEF", _ => Task.CompletedTask, new DefendIntent());
            defState.FollowUpState = e.Monster!.NextMove;
            e.Monster!.SetMoveImmediate(defState, true);
        }

        for (var i = 0; i < 15; i++)
            await CardPileCmd.AddGeneratedCardToCombat(ctx.Combat.CreateCard<DefendSpearGuard>(ctx.Player), PileType.Draw, ctx.Player);

        // WeaponMaster: upgrade adds Innate, clones chosen Attack into draw pile at turn start
        var wmUpg = await ctx.AddCardToHand<WeaponMaster>();
        CardCmd.Upgrade(wmUpg);
        Assert.IsTrue(wmUpg.Keywords.Contains(CardKeyword.Innate), "Upgraded WeaponMaster must be Innate.");
        await ctx.PlayCard(wmUpg);

        var totalStrikesBefore = ctx.Player.GetHand().Concat(ctx.Player.GetDrawPile()).Concat(ctx.Player.GetDiscardPile())
            .Count(c => c is StrikeSpearGuard);
        await ctx.AdvanceToNextPlayerTurn();
        // Ensure there's at least one Attack in hand for WeaponMaster on next turn
        if (!ctx.Player.GetHand().Any(c => c.Type == CardType.Attack))
        {
            await ctx.AddCardToHand<StrikeSpearGuard>();
            totalStrikesBefore++;
        }
        await ctx.AdvanceToNextPlayerTurn();
        var totalStrikesAfter = ctx.Player.GetHand().Concat(ctx.Player.GetDrawPile()).Concat(ctx.Player.GetDiscardPile())
            .Count(c => c is StrikeSpearGuard);
        Assert.IsTrue(totalStrikesAfter >= totalStrikesBefore + 1,
            $"WeaponMaster must clone an Attack into draw pile (before={totalStrikesBefore}, after={totalStrikesAfter}).");

        // AlignedResponse: 2->1C, draws 2 per enemy receiving Standoff (including Grudge!)
        var arBase = await ctx.AddCardToHand<AlignedResponse>();
        var arUpg = await ctx.AddCardToHand<AlignedResponse>();
        CardCmd.Upgrade(arUpg);
        Assert.AreEqual(2, arBase.EnergyCost.GetWithModifiers(CostModifiers.All));
        Assert.AreEqual(1, arUpg.EnergyCost.GetWithModifiers(CostModifiers.All));
        await ctx.PlayCard(arBase);

        await ctx.ClearHand();
        await ctx.PlayCard(await ctx.AddCardToHand<YouAreTheOne>(), enemies[0]);
        Assert.AreEqual(2, ctx.Player.GetHand().Count,
            "AlignedResponse must draw 2 cards when applying Standoff.");

        await ctx.PlayCard(await ctx.AddCardToHand<Grudge>());
        await ctx.ClearHand();
        await ctx.PlayCard(await ctx.AddCardToHand<PierceThrough>(), enemies[1]);
        Assert.AreEqual(2, ctx.Player.GetHand().Count,
            "AlignedResponse must also trigger on Standoff applied by Grudge.");

        // GradualProgress: 2->1C, keeps Ethereal, +1 draw per 15 counter
        var gpUpg = await ctx.AddCardToHand<GradualProgress>();
        CardCmd.Upgrade(gpUpg);
        Assert.AreEqual(1, gpUpg.EnergyCost.GetWithModifiers(CostModifiers.All));
        Assert.IsTrue(gpUpg.Keywords.Contains(CardKeyword.Ethereal),
            "Upgraded GradualProgress must keep Ethereal.");
        await ctx.PlayCard(gpUpg);
        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, -SpearGuardModel.GetCrossTurnPlayCount(ctx.Player) + 30);
        for (var i = 0; i < 10; i++)
            await CardPileCmd.AddGeneratedCardToCombat(ctx.Combat.CreateCard<DefendSpearGuard>(ctx.Player), PileType.Draw, ctx.Player);
        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(7, ctx.Player.GetHand().Count,
            "GradualProgress at counter 30 must draw 5 + 2 = 7 cards.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task BattleTestedAndSteadyResolveWork(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemies = ctx.Combat.HittableEnemies.ToList();
        var origMoves = enemies.Select(e => e.Monster!.NextMove).ToList();
        for (var i = 0; i < enemies.Count; i++)
        {
            var e = enemies[i];
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
            var defState = new MoveState("TEST_DEF", _ => Task.CompletedTask, new DefendIntent());
            defState.FollowUpState = origMoves[i];
            e.Monster!.SetMoveImmediate(defState, true);
        }

        // BattleTested: 1->0C, no HP loss (even after blocked attack) preserves Plating
        var btUpg = await ctx.AddCardToHand<BattleTested>();
        CardCmd.Upgrade(btUpg);
        Assert.AreEqual(0, btUpg.EnergyCost.GetWithModifiers(CostModifiers.All));
        await ctx.PlayCard(btUpg);
        var atkBlocked = new MoveState(
            "TEST_BLK_ATK",
            async _ => await DamageCmd.Attack(2m).FromMonster(enemies[0].Monster!).Execute(new BlockingPlayerChoiceContext()),
            new SingleAttackIntent(2));
        atkBlocked.FollowUpState = origMoves[0];
        enemies[0].Monster!.SetMoveImmediate(atkBlocked, true);
        Assert.AreEqual(4, ctx.Player.Creature.GetPowerAmount<PlatingPower>());
        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(4, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "BattleTested must preserve Plating when attack is fully blocked (0 HP lost).");

        // Unblocked HP loss allows Plating to decay normally
        var atkUnblocked = new MoveState(
            "TEST_UNBLK_ATK",
            async _ => await DamageCmd.Attack(10m).FromMonster(enemies[0].Monster!).Execute(new BlockingPlayerChoiceContext()),
            new SingleAttackIntent(10));
        atkUnblocked.FollowUpState = origMoves[0];
        enemies[0].Monster!.SetMoveImmediate(atkUnblocked, true);
        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(3, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "Plating must decay from 4 to 3 after taking unblocked HP loss.");

        // SteadyResolve: clears & negates Frail only; upgraded clears & negates Frail + Vulnerable
        await PowerCmd.Apply<FrailPower>(choice, ctx.Player.Creature, 2m, enemies[0], null);
        await PowerCmd.Apply<VulnerablePower>(choice, ctx.Player.Creature, 2m, enemies[0], null);
        await ctx.PlayCard(await ctx.AddCardToHand<SteadyResolve>());
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<FrailPower>(), "SteadyResolve must clear Frail.");
        Assert.AreEqual(2, ctx.Player.Creature.GetPowerAmount<VulnerablePower>(), "Base SteadyResolve keeps Vulnerable.");
        await PowerCmd.Apply<FrailPower>(choice, ctx.Player.Creature, 2m, enemies[0], null);
        await PowerCmd.Apply<VulnerablePower>(choice, ctx.Player.Creature, 2m, enemies[0], null);
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<FrailPower>(), "SteadyResolve must negate new Frail.");
        Assert.AreEqual(4, ctx.Player.Creature.GetPowerAmount<VulnerablePower>(), "Base SteadyResolve does not negate Vulnerable.");

        var srUpg = await ctx.AddCardToHand<SteadyResolve>();
        CardCmd.Upgrade(srUpg);
        await ctx.PlayCard(srUpg);
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<VulnerablePower>(), "SteadyResolve+ must clear Vulnerable.");
        await PowerCmd.Apply<FrailPower>(choice, ctx.Player.Creature, 2m, enemies[0], null);
        await PowerCmd.Apply<VulnerablePower>(choice, ctx.Player.Creature, 2m, enemies[0], null);
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<FrailPower>(), "SteadyResolve+ must negate Frail.");
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<VulnerablePower>(), "SteadyResolve+ must negate Vulnerable.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task InertiaGrantsTempStrengthBeforeLinkedEffectsOnFirstLinkedPlayOnly(TestContext ctx)
    {
        var enemies = ctx.Combat.HittableEnemies.ToList();
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
            var defState = new MoveState("TEST_DEF", _ => Task.CompletedTask, new DefendIntent());
            defState.FollowUpState = e.Monster!.NextMove;
            e.Monster!.SetMoveImmediate(defState, true);
        }

        await ctx.PlayCard(await ctx.AddCardToHand<Inertia>()); // 2 temp Str per triggered card

        // Playing a Linked card ALONE consumes Inertia for this turn!
        await ctx.ClearHand();
        await ctx.PlayCard(await ctx.AddCardToHand<LingeringMight>(), enemies[0]);
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<StrengthPower>());

        await ctx.AddCardToHand<LingeringMight>();
        await ctx.PlayCard(await ctx.AddCardToHand<Leeway>());
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<StrengthPower>(),
            "Second Linked play this turn must not trigger Inertia after first Linked play had 0 targets.");

        // Next turn: 1st Linked play triggers 2 cards => +4 temp Str BEFORE LingeringMight deals 8+4=12
        await ctx.AdvanceToNextPlayerTurn();
        foreach (var e in enemies)
            await CreatureCmd.SetCurrentHp(e, 500);
        await ctx.ClearHand();
        await ctx.AddCardToHand<LingeringMight>();
        await ctx.AddCardToHand<WellPracticed>();
        await ctx.PlayCard(await ctx.AddCardToHand<Leeway>());
        Assert.AreEqual(4, ctx.Player.Creature.GetPowerAmount<StrengthPower>(),
            "Inertia must grant 2*2=4 temporary Strength on first Linked play.");
        Assert.AreEqual(12, 500 * enemies.Count - enemies.Sum(e => e.CurrentHp),
            "LingeringMight Linked damage must immediately benefit from Inertia's +4 Strength (8+4=12).");

        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<StrengthPower>(),
            "Temporary Strength from Inertia must expire at turn end.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task SimplifyConvertsActiveToLinkedEffectOnly(TestContext ctx)
    {
        var enemies = ctx.Combat.HittableEnemies.ToList();
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }

        await ctx.ClearHand();
        var alreadyLinked = await ctx.AddCardToHand<LingeringMight>();
        var powerCard = await ctx.AddCardToHand<AddedHook>();
        var throwSpear = await ctx.AddCardToHand<ThrowSpear>();
        var simplify = await ctx.AddCardToHand<Simplify>();
        Assert.AreEqual(1, simplify.EnergyCost.GetWithModifiers(CostModifiers.All));
        Assert.IsTrue(simplify.Keywords.Contains(CardKeyword.Exhaust));

        await ctx.PlayCard(simplify);
        Assert.IsTrue(SpearGuardModel.IsSimplified(throwSpear),
            "Simplify must select ThrowSpear (skipping Linked and Power cards).");
        Assert.IsTrue(throwSpear.Keywords.Contains(SpearGuardKeywords.Linked),
            "Simplified card must gain Linked keyword.");
        Assert.IsTrue(!SpearGuardModel.IsSimplified(alreadyLinked) && !SpearGuardModel.IsSimplified(powerCard),
            "Simplify must exclude Linked and Power cards.");
        var desc = throwSpear.GetDescriptionForPile(PileType.Hand);
        Assert.IsTrue(desc.Contains("连携") || desc.Contains("Linked"),
            $"Simplified card description must include Linked prefix: '{desc}'.");

        // Active play of simplified ThrowSpear must suppress its own 15 dmg & Unarmed, while still triggering LingeringMight (8)
        var hpBefore = enemies.Sum(e => e.CurrentHp);
        await ctx.PlayCard(throwSpear, enemies[0]);
        Assert.AreEqual(8, hpBefore - enemies.Sum(e => e.CurrentHp),
            "Active play of simplified ThrowSpear must suppress 15 dmg and only trigger LingeringMight (8).");
        Assert.IsTrue(!ctx.Player.Creature.IsUnarmed(),
            "Active play of simplified ThrowSpear must not grant Unarmed.");

        // Triggering simplified ThrowSpear via Linked executes its original 15 dmg + Unarmed without extra play count
        await ctx.ClearHand();
        await CardPileCmd.Add(throwSpear, PileType.Hand);
        hpBefore = enemies.Sum(e => e.CurrentHp);
        var playsBefore = ctx.Player.GetTurnPlayCount();
        await ctx.PlayCard(await ctx.AddCardToHand<Leeway>());
        Assert.AreEqual(15, hpBefore - enemies.Sum(e => e.CurrentHp),
            "Linked trigger of simplified ThrowSpear must deal 15 damage.");
        Assert.IsTrue(ctx.Player.Creature.IsUnarmed(),
            "Linked trigger of simplified ThrowSpear must grant Unarmed.");
        Assert.AreEqual(PileType.Discard, throwSpear.Pile?.Type,
            "Triggered simplified card must discard normally.");
        Assert.AreEqual(playsBefore + 1, ctx.Player.GetTurnPlayCount(),
            "Triggered simplified card must not count as an extra card play.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task LastStandBackAndForthIronWallEyeForAnEyeAndStepByStepWork(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemies = ctx.Combat.HittableEnemies.ToList();
        var origMoves = enemies.Select(e => e.Monster!.NextMove).ToList();
        for (var i = 0; i < enemies.Count; i++)
        {
            var e = enemies[i];
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
            var defState = new MoveState("TEST_DEF", _ => Task.CompletedTask, new DefendIntent());
            defState.FollowUpState = origMoves[i];
            e.Monster!.SetMoveImmediate(defState, true);
        }
        await PowerCmd.Apply<StrengthPower>(choice, ctx.Player.Creature, 5m, ctx.Player.Creature, null);
        await ctx.ClearHand();
        await ctx.AddCardToHand<BackAndForth>();
        await ctx.AddCardToHand<WellPracticed>(); // 2 Linked cards triggered => 2 hits of 3 = 6 AoE
        var hpBefore = enemies.Sum(e => e.CurrentHp);
        await ctx.PlayCard(await ctx.AddCardToHand<Leeway>());
        Assert.AreEqual(6 * enemies.Count, hpBefore - enemies.Sum(e => e.CurrentHp),
            "Linked BackAndForth with 2 triggered cards must deal 2x3=6 unpowered AoE to each enemy.");

        hpBefore = enemies.Sum(e => e.CurrentHp);
        await ctx.PlayCard(await ctx.AddCardToHand<BackAndForth>()); // 1 Linked batch this turn => 5 AoE
        Assert.AreEqual(5 * enemies.Count, hpBefore - enemies.Sum(e => e.CurrentHp),
            "Active BackAndForth after 1 Linked batch must deal 5 unpowered AoE to each enemy.");

        // LastStand: active retrieves up to 3 cards from discard; Linked gains 8 Block + Dex
        await ctx.ClearHand();
        await PowerCmd.Apply<DexterityPower>(choice, ctx.Player.Creature, 2m, ctx.Player.Creature, null);
        var blockBefore = ctx.Player.Creature.Block;
        await ctx.AddCardToHand<LastStand>();
        await ctx.PlayCard(await ctx.AddCardToHand<LingeringMight>(), enemies[0]);
        Assert.AreEqual(blockBefore + 10, ctx.Player.Creature.Block,
            "Linked LastStand with +2 Dex must gain 8+2=10 Block.");

        await ctx.ClearHand();
        foreach (var oldDiscard in PileType.Discard.GetPile(ctx.Player).Cards.ToList())
            await CardCmd.Exhaust(choice, oldDiscard);
        var d1 = await ctx.AddCardToDiscard<StrikeSpearGuard>();
        var d2 = await ctx.AddCardToDiscard<DefendSpearGuard>();
        await ctx.PlayCard(await ctx.AddCardToHand<LastStand>());
        Assert.IsTrue(d1.Pile?.Type == PileType.Hand && d2.Pile?.Type == PileType.Hand,
            "Active LastStand must retrieve cards from discard pile into hand.");

        // IronWall: costs 1 less per living Standoff enemy
        var ironWall = await ctx.AddCardToHand<IronWall>();
        Assert.AreEqual(3, ironWall.EnergyCost.GetWithModifiers(CostModifiers.All));
        await SpearGuardCmd.ApplyStandoff(choice, enemies[0], 2, ctx.Player.Creature, null);
        await SpearGuardCmd.ApplyStandoff(choice, enemies[1], 2, ctx.Player.Creature, null);
        Assert.AreEqual(1, ironWall.EnergyCost.GetWithModifiers(CostModifiers.All),
            "IronWall with 2 Standoff enemies must cost 1.");

        // StepByStep: 1->0C, independent 1.5x multiplier vs Standoff enemy
        var strPower = ctx.Player.Creature.GetPower<StrengthPower>();
        if (strPower != null) await PowerCmd.Remove(strPower);
        var sbs = await ctx.AddCardToHand<StepByStep>();
        CardCmd.Upgrade(sbs);
        Assert.AreEqual(0, sbs.EnergyCost.GetWithModifiers(CostModifiers.All));
        await ctx.PlayCard(sbs);
        hpBefore = enemies[0].CurrentHp;
        await ctx.PlayCard(await ctx.AddCardToHand<StrikeSpearGuard>(), enemies[0]);
        // 6 * 1.75 * 1.5 = 15.75 -> 15
        Assert.AreEqual(hpBefore - 15, enemies[0].CurrentHp,
            "StepByStep must stack independently with Standoff (6 * 1.75 * 1.5 = 15).");

        // EyeForAnEye: 2 blocked hits => +8 temp Strength next turn, expiring turn after
        await ctx.ClearHand();
        await ctx.PlayCard(await ctx.AddCardToHand<EyeForAnEye>());
        await ctx.PlayCard(await ctx.AddCardToHand<DefendSpearGuard>());
        var atk2 = new MoveState(
            "TEST_EYE_ATK",
            async _ => await DamageCmd.Attack(2m).FromMonster(enemies[0].Monster!).WithHitCount(2).Execute(new BlockingPlayerChoiceContext()),
            new MultiAttackIntent(2, 2));
        atk2.FollowUpState = origMoves[0];
        enemies[0].Monster!.SetMoveImmediate(atk2, true);
        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(8, ctx.Player.Creature.GetPowerAmount<StrengthPower>(),
            "EyeForAnEye after 2 hits must grant 2*4=8 temporary Strength next turn.");
        Assert.IsTrue(!ctx.Player.Creature.HasPower<StepByStepPower>(),
            "StepByStepPower must expire at player turn end.");
        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<StrengthPower>(),
            "EyeForAnEye temporary Strength must expire after its turn.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task GoWithMomentumMakesHandFreeOnCounterMultiples(TestContext ctx)
    {
        await ctx.PlayCard(await ctx.AddCardToHand<GoWithMomentum>());

        var heavy = await ctx.AddCardToHand<IronWall>();
        var xCard = await ctx.AddCardToHand<WildThrust>();

        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, 10 - ctx.Player.GetCrossTurnPlayCount());
        Assert.AreEqual(3, heavy.EnergyCost.GetWithModifiers(CostModifiers.All),
            "Base GoWithMomentum (12) must not discount at counter 10.");

        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, 1); // 11
        Assert.AreEqual(3, heavy.EnergyCost.GetWithModifiers(CostModifiers.All),
            "Base GoWithMomentum (12) must not discount at counter 11.");

        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, 1); // 12
        Assert.AreEqual(0, heavy.EnergyCost.GetWithModifiers(CostModifiers.All),
            "Base GoWithMomentum (12) must make cards in hand cost 0 at counter 12.");
        Assert.IsTrue(xCard.EnergyCost.CostsX,
            "GoWithMomentum must not override X-cost cards.");

        ctx.Player.PlayerCombatState!.Energy = 3;
        await ctx.PlayCard(heavy);
        Assert.AreEqual(13, ctx.Player.GetCrossTurnPlayCount(), "Playing at 12 advances counter to 13.");
        var heavy2 = await ctx.AddCardToHand<IronWall>();
        Assert.AreEqual(3, heavy2.EnergyCost.GetWithModifiers(CostModifiers.All),
            "After counter advances to 13, costs must return to normal.");

        // Upgraded: multiple of 10
        await PowerCmd.Remove(ctx.Player.Creature.GetPower<GoWithMomentumPower>()!);
        var upg = await ctx.AddCardToHand<GoWithMomentum>();
        CardCmd.Upgrade(upg);
        await ctx.PlayCard(upg);
        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, 20 - ctx.Player.GetCrossTurnPlayCount());
        Assert.AreEqual(0, heavy2.EnergyCost.GetWithModifiers(CostModifiers.All),
            "Upgraded GoWithMomentum+ (10) must make cards in hand cost 0 at counter 20.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task FriendOfTheGuildOffersLinkedCardAndUpgradedGrantsSly(TestContext ctx)
    {
        var baseCard = await ctx.AddCardToHand<FriendOfTheGuild>();
        Assert.IsTrue(baseCard.Keywords.Contains(CardKeyword.Innate), "FriendOfTheGuild must be Innate.");
        await ctx.PlayCard(baseCard);

        await ctx.ClearHand();
        await ctx.AdvanceToNextPlayerTurn();
        var addedBase = ctx.Player.GetHand().Where(c => c.Keywords.Contains(SpearGuardKeywords.Linked)).ToList();
        Assert.IsTrue(addedBase.Count >= 1, "Base FriendOfTheGuild must add a Linked card at turn start.");
        Assert.IsTrue(addedBase.Any(c => !c.Keywords.Contains(CardKeyword.Sly)),
            "Base FriendOfTheGuild must not grant Sly to the chosen card.");

        // Upgraded: removes base power to isolate check
        var basePower = ctx.Player.Creature.GetPower<FriendOfTheGuildPower>();
        if (basePower != null) await PowerCmd.Remove(basePower);
        await ctx.ClearHand();
        var upgCard = await ctx.AddCardToHand<FriendOfTheGuild>();
        CardCmd.Upgrade(upgCard);
        await ctx.PlayCard(upgCard);

        await ctx.ClearHand();
        await ctx.AdvanceToNextPlayerTurn();
        var addedSlyLinked = ctx.Player.GetHand()
            .Where(c => c.Keywords.Contains(SpearGuardKeywords.Linked) && c.Keywords.Contains(CardKeyword.Sly))
            .ToList();
        Assert.IsTrue(addedSlyLinked.Count >= 1,
            "Upgraded FriendOfTheGuild+ must add a Linked card with Sly at turn start.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task AdjustmentLosesUpToTwoPlatingDrawsAppliesStandoffAndExhaustsOnLinked(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        // Seed draw pile with enough cards
        for (var i = 0; i < 10; i++)
            await CardPileCmd.AddGeneratedCardToCombat(ctx.Combat.CreateCard<DefendSpearGuard>(ctx.Player), PileType.Draw, ctx.Player);

        // Case 1: 4 Plating -> 2 Plating, draw 3, apply 2 Standoff
        Assert.AreEqual(4, ctx.Player.Creature.GetPowerAmount<PlatingPower>());
        await ctx.ClearHand();
        var adj1 = await ctx.AddCardToHand<Adjustment>();
        Assert.AreEqual(1, adj1.EnergyCost.GetWithModifiers(CostModifiers.All));
        var handBefore = ctx.Player.GetHand().Count; // 1 (adj1)
        await ctx.PlayCard(adj1, enemy);
        Assert.AreEqual(2, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "Adjustment must remove 2 Plating when player has 4.");
        Assert.AreEqual(handBefore - 1 + 3, ctx.Player.GetHand().Count,
            "Adjustment must draw 3 cards.");
        Assert.AreEqual(2, enemy.GetStandoffAmount(),
            "Adjustment must apply 2 Standoff.");

        // Case 2: 1 Plating (insufficient) -> 0 Plating, STILL draws 3 and applies 2 Standoff
        var plating = ctx.Player.Creature.GetPower<PlatingPower>()!;
        await PowerCmd.ModifyAmount(choice, plating, -1m, ctx.Player.Creature, null);
        Assert.AreEqual(1, ctx.Player.Creature.GetPowerAmount<PlatingPower>());
        await ctx.ClearHand();
        var adj2 = await ctx.AddCardToHand<Adjustment>();
        CardCmd.Upgrade(adj2);
        Assert.AreEqual(0, adj2.EnergyCost.GetWithModifiers(CostModifiers.All), "Upgraded Adjustment+ must cost 0.");
        await ctx.PlayCard(adj2, enemy);
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "Adjustment with 1 Plating must remove remaining Plating down to 0.");
        Assert.AreEqual(3, ctx.Player.GetHand().Count,
            "Adjustment with insufficient Plating must still draw 3 cards.");
        Assert.AreEqual(4, enemy.GetStandoffAmount(),
            "Adjustment with insufficient Plating must still apply 2 Standoff.");

        // Case 3: IStandoffApplierCard discount via ShaftSweep
        await ctx.PlayCard(await ctx.AddCardToHand<ShaftSweep>());
        var adjDiscount = await ctx.AddCardToHand<Adjustment>();
        Assert.AreEqual(0, adjDiscount.EnergyCost.GetWithModifiers(CostModifiers.All),
            "ShaftSweep must discount Adjustment as an IStandoffApplierCard.");

        // Case 4: Linked trigger exhausts Adjustment
        await ctx.ClearHand();
        var adjLinked = await ctx.AddCardToHand<Adjustment>();
        await ctx.PlayCard(await ctx.AddCardToHand<LingeringMight>(), enemy);
        Assert.AreEqual(PileType.Exhaust, adjLinked.Pile?.Type,
            "Linked Adjustment must be Exhausted rather than Discarded.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task OverworkBoostsAttackDamageAddsDazedAndCanBePlayedToDiscard(TestContext ctx)
    {
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        await ctx.ClearHand();
        var overwork = await ctx.AddCardToHand<Overwork>();
        var upgOverwork = ctx.Combat.CreateCard<Overwork>(ctx.Player);
        CardCmd.Upgrade(upgOverwork);
        Assert.IsTrue(!overwork.Keywords.Contains(CardKeyword.Retain), "Base Overwork must not have Retain.");
        Assert.IsTrue(upgOverwork.Keywords.Contains(CardKeyword.Retain), "Upgraded Overwork+ must have Retain.");

        // Playing a Skill while Overwork is in hand adds no Dazed
        await ctx.PlayCard(await ctx.AddCardToHand<DefendSpearGuard>());
        Assert.AreEqual(0, ctx.Player.GetDiscardPile().OfType<Dazed>().Count(),
            "Playing a Skill must not trigger Overwork Dazed.");

        // Playing an Attack while Overwork is in hand deals +50% (6 -> 9) and adds 1 Dazed
        var hpBefore = enemy.CurrentHp;
        await ctx.PlayCard(await ctx.AddCardToHand<StrikeSpearGuard>(), enemy);
        Assert.AreEqual(hpBefore - 9, enemy.CurrentHp,
            "Strike with Overwork in hand must deal 6 * 1.5 = 9 damage.");
        Assert.AreEqual(1, ctx.Player.GetDiscardPile().OfType<Dazed>().Count(),
            "Playing an Attack with Overwork in hand must add 1 Dazed to discard pile.");

        // Active play of Overwork does nothing and sends it to discard pile
        await ctx.PlayCard(overwork);
        Assert.AreEqual(PileType.Discard, overwork.Pile?.Type,
            "Actively playing Overwork must send it to discard pile.");

        hpBefore = enemy.CurrentHp;
        await ctx.PlayCard(await ctx.AddCardToHand<StrikeSpearGuard>(), enemy);
        Assert.AreEqual(hpBefore - 6, enemy.CurrentHp,
            "After Overwork leaves hand, Strike must return to 6 damage.");
        Assert.AreEqual(1, ctx.Player.GetDiscardPile().OfType<Dazed>().Count(),
            "After Overwork leaves hand, playing an Attack must not add Dazed.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task ThroatCutDealsDamageAndReducesCounter(TestContext ctx)
    {
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, 10 - ctx.Player.GetCrossTurnPlayCount());
        var hpBefore = enemy.CurrentHp;
        await ctx.PlayCard(await ctx.AddCardToHand<ThroatCut>(), enemy);
        Assert.AreEqual(hpBefore - 16, enemy.CurrentHp, "Base ThroatCut must deal 16 damage.");
        Assert.AreEqual(5, ctx.Player.GetCrossTurnPlayCount(),
            "ThroatCut increments counter 10->11 on play, then reduces by 6 to 5.");

        var upg = await ctx.AddCardToHand<ThroatCut>();
        CardCmd.Upgrade(upg);
        hpBefore = enemy.CurrentHp;
        await ctx.PlayCard(upg, enemy);
        Assert.AreEqual(hpBefore - 20, enemy.CurrentHp, "Upgraded ThroatCut+ must deal 20 damage.");
        Assert.AreEqual(0, ctx.Player.GetCrossTurnPlayCount(),
            "ThroatCut counter reduction must clamp at 0.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task CloseCombatLosesTempStrengthAndMultiHits(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        await PowerCmd.Apply<StrengthPower>(choice, ctx.Player.Creature, 15m, ctx.Player.Creature, null);
        var hpBefore = enemy.CurrentHp;
        await ctx.PlayCard(await ctx.AddCardToHand<CloseCombat>(), enemy);
        // Strength 15 - 10 = 5 => (1 + 5) * 8 = 48
        Assert.AreEqual(hpBefore - 48, enemy.CurrentHp,
            "Base CloseCombat with 15 Strength must lose 10 temp Strength and hit 8 times for 6 (48 total).");
        Assert.AreEqual(5, ctx.Player.Creature.GetPowerAmount<StrengthPower>(),
            "Strength must remain reduced by 10 until end of turn.");

        await ctx.AdvanceToNextPlayerTurn();
        Assert.AreEqual(15, ctx.Player.Creature.GetPowerAmount<StrengthPower>(),
            "CloseCombat temporary Strength loss must restore on next turn.");

        // Upgraded: 10 hits of (1 + 5) = 60
        var upg = await ctx.AddCardToHand<CloseCombat>();
        CardCmd.Upgrade(upg);
        hpBefore = enemy.CurrentHp;
        await ctx.PlayCard(upg, enemy);
        Assert.AreEqual(hpBefore - 60, enemy.CurrentHp,
            "Upgraded CloseCombat+ with 15 Strength must hit 10 times for 6 (60 total).");

        await ctx.AdvanceToNextPlayerTurn();
        // With UnarmedPower + 6 Strength => (5 + 6 - 10) * 8 = 8
        await PowerCmd.Remove(ctx.Player.Creature.GetPower<StrengthPower>()!);
        await PowerCmd.Apply<StrengthPower>(choice, ctx.Player.Creature, 6m, ctx.Player.Creature, null);
        await SpearGuardCmd.ApplyUnarmed(choice, ctx.Player.Creature, 1, null);
        hpBefore = enemy.CurrentHp;
        await ctx.PlayCard(await ctx.AddCardToHand<CloseCombat>(), enemy);
        Assert.AreEqual(hpBefore - 8, enemy.CurrentHp,
            "CloseCombat with Unarmed (base 5) and 6 Strength (minus 10) must deal 8 * 1 = 8 damage.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task CaptureTheKingHitsHighestMaxHpOnKill(TestContext ctx)
    {
        var enemies = ctx.Combat.HittableEnemies.ToList();
        Assert.IsTrue(enemies.Count >= 3, "Expected 3-enemy CorpseSlugsNormal encounter.");
        var e0 = enemies[0];
        var e1 = enemies[1];
        var e2 = enemies[2];

        await CreatureCmd.SetMaxHp(e0, 10);
        await CreatureCmd.SetCurrentHp(e0, 10);
        await CreatureCmd.SetMaxHp(e1, 200);
        await CreatureCmd.SetCurrentHp(e1, 200);
        await CreatureCmd.SetMaxHp(e2, 300);
        await CreatureCmd.SetCurrentHp(e2, 150); // Lower current HP, higher Max HP!

        // Non-lethal hit on e1 deals 20, does NOT trigger secondary hit on e2
        await ctx.PlayCard(await ctx.AddCardToHand<CaptureTheKing>(), e1);
        Assert.AreEqual(180, e1.CurrentHp, "Non-lethal CaptureTheKing must deal 20 damage.");
        Assert.AreEqual(150, e2.CurrentHp, "Non-lethal CaptureTheKing must not hit e2.");

        // Lethal hit on e0 kills e0 and hits e2 (MaxHP 300), NOT e1 (MaxHP 200)
        await ctx.PlayCard(await ctx.AddCardToHand<CaptureTheKing>(), e0);
        Assert.IsTrue(!e0.IsAlive, "CaptureTheKing must kill e0.");
        Assert.AreEqual(180, e1.CurrentHp, "Secondary hit must not target e1 (lower MaxHP).");
        Assert.AreEqual(150 - 15, e2.CurrentHp, "Secondary hit must deal 15 to e2 (highest MaxHP).");

        // Upgraded lethal hit check
        await CreatureCmd.SetMaxHp(e1, 10);
        await CreatureCmd.SetCurrentHp(e1, 10);
        var upg = await ctx.AddCardToHand<CaptureTheKing>();
        CardCmd.Upgrade(upg);
        var e2Before = e2.CurrentHp;
        await ctx.PlayCard(upg, e1);
        Assert.AreEqual(e2Before - 18, e2.CurrentHp, "Upgraded CaptureTheKing+ secondary hit must deal 18.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task HatredScalesOnStandoffAcrossPilesAndReturnsFromDiscard(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        await ctx.ClearHand();
        var inHand = await ctx.AddCardToHand<Hatred>();
        CardCmd.Upgrade(inHand);
        Assert.AreEqual(0, inHand.EnergyCost.GetWithModifiers(CostModifiers.All), "Upgraded Hatred+ must cost 0.");

        var inDraw = ctx.Combat.CreateCard<Hatred>(ctx.Player);
        await CardPileCmd.AddGeneratedCardToCombat(inDraw, PileType.Draw, ctx.Player, CardPilePosition.Top);

        var inDiscard = await ctx.AddCardToDiscard<Hatred>();

        var inExhaust = await ctx.AddCardToHand<Hatred>();
        await CardCmd.Exhaust(choice, inExhaust);

        await SpearGuardCmd.ApplyStandoff(choice, enemy, 1, ctx.Player.Creature, null);

        Assert.AreEqual(13, (int)inHand.DynamicVars.Damage.BaseValue, "Hatred in Hand must gain +6 damage.");
        Assert.AreEqual(13, (int)inDraw.DynamicVars.Damage.BaseValue, "Hatred in Draw must gain +6 damage.");
        Assert.AreEqual(13, (int)inDiscard.DynamicVars.Damage.BaseValue, "Hatred in Discard must gain +6 damage.");
        Assert.AreEqual(PileType.Hand, inDiscard.Pile?.Type, "Hatred in Discard must return to Hand.");
        Assert.AreEqual(PileType.Exhaust, inExhaust.Pile?.Type, "Hatred in Exhaust must stay in Exhaust.");
        Assert.AreEqual(7, (int)inExhaust.DynamicVars.Damage.BaseValue, "Hatred in Exhaust must not scale.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task StrategicStrikeDrawsAndReducesCostOnLinked(TestContext ctx)
    {
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        for (var i = 0; i < 10; i++)
            await CardPileCmd.AddGeneratedCardToCombat(ctx.Combat.CreateCard<DefendSpearGuard>(ctx.Player), PileType.Draw, ctx.Player);

        await ctx.ClearHand();
        var s = await ctx.AddCardToHand<StrategicStrike>();
        Assert.IsTrue(s.Tags.Contains(CardTag.Strike), "StrategicStrike must have Strike tag.");
        Assert.AreEqual(6, s.EnergyCost.GetWithModifiers(CostModifiers.All), "Base StrategicStrike must cost 6.");

        var sUpg = ctx.Combat.CreateCard<StrategicStrike>(ctx.Player);
        CardCmd.Upgrade(sUpg);
        Assert.AreEqual(5, sUpg.EnergyCost.GetWithModifiers(CostModifiers.All), "Upgraded StrategicStrike+ must cost 5.");

        // Active play: 20 dmg + draw 3
        var hpBefore = enemy.CurrentHp;
        await ctx.PlayCard(s, enemy);
        Assert.AreEqual(hpBefore - 20, enemy.CurrentHp, "StrategicStrike must deal 20 damage.");
        Assert.AreEqual(3, ctx.Player.GetHand().Count, "Active StrategicStrike must draw 3 cards.");

        // Linked trigger: draw 1 + cost permanently reduced by 1 (6 -> 5 -> 4)
        await ctx.ClearHand();
        await CardPileCmd.Add(s, PileType.Hand);
        await ctx.PlayCard(await ctx.AddCardToHand<LingeringMight>(), enemy);
        Assert.AreEqual(5, s.EnergyCost.GetWithModifiers(CostModifiers.All),
            "First Linked trigger must reduce StrategicStrike cost from 6 to 5.");
        Assert.AreEqual(1, ctx.Player.GetHand().Count, "Linked StrategicStrike must draw 1 card.");

        await ctx.ClearHand();
        await CardPileCmd.Add(s, PileType.Hand);
        await ctx.PlayCard(await ctx.AddCardToHand<LingeringMight>(), enemy);
        Assert.AreEqual(4, s.EnergyCost.GetWithModifiers(CostModifiers.All),
            "Second Linked trigger must reduce StrategicStrike cost from 5 to 4.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task PenetrateAppliesStandoffAndDamagesAllStandoffEnemies(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemies = ctx.Combat.HittableEnemies.ToList();
        Assert.IsTrue(enemies.Count >= 3, "Expected 3-enemy CorpseSlugsNormal encounter.");
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }

        // Pre-apply Standoff to e1 only
        await SpearGuardCmd.ApplyStandoff(choice, enemies[1], 1, ctx.Player.Creature, null);

        // ShaftSweep discount check (IStandoffApplierCard)
        await ctx.PlayCard(await ctx.AddCardToHand<ShaftSweep>());
        var pen = await ctx.AddCardToHand<Penetrate>();
        Assert.AreEqual(0, pen.EnergyCost.GetWithModifiers(CostModifiers.All),
            "ShaftSweep must discount Penetrate as an IStandoffApplierCard.");

        var e0Before = enemies[0].CurrentHp;
        var e1Before = enemies[1].CurrentHp;
        var e2Before = enemies[2].CurrentHp;
        await ctx.PlayCard(pen, enemies[0]);
        Assert.AreEqual(1, enemies[0].GetStandoffAmount(), "Penetrate must apply 1 Standoff to target.");
        // floor(15 * 1.75) = 26
        Assert.AreEqual(e0Before - 26, enemies[0].CurrentHp, "Target (now Standoff) must take 26 damage.");
        Assert.AreEqual(e1Before - 26, enemies[1].CurrentHp, "Other Standoff enemy must take 26 damage.");
        Assert.AreEqual(e2Before, enemies[2].CurrentHp, "Non-Standoff enemy must take 0 damage.");

        var penUpg = await ctx.AddCardToHand<Penetrate>();
        CardCmd.Upgrade(penUpg);
        e0Before = enemies[0].CurrentHp;
        e1Before = enemies[1].CurrentHp;
        e2Before = enemies[2].CurrentHp;
        await ctx.PlayCard(penUpg, enemies[0]);
        // floor(18 * 1.75) = 31
        Assert.AreEqual(e0Before - 31, enemies[0].CurrentHp, "Upgraded Penetrate+ must deal 31 to e0.");
        Assert.AreEqual(e1Before - 31, enemies[1].CurrentHp, "Upgraded Penetrate+ must deal 31 to e1.");
        Assert.AreEqual(e2Before, enemies[2].CurrentHp, "Upgraded Penetrate+ must deal 0 to non-Standoff e2.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task StormTheFortGrantsExtraTurnAndExhaustsOnKillPlusLinkedAoe(TestContext ctx)
    {
        var enemies = ctx.Combat.HittableEnemies.ToList();
        Assert.IsTrue(enemies.Count >= 2, "Expected multi-enemy encounter.");
        var e0 = enemies[0];
        var e1 = enemies[1];
        await CreatureCmd.SetMaxHp(e0, 10);
        await CreatureCmd.SetCurrentHp(e0, 10);
        await CreatureCmd.SetMaxHp(e1, 500);
        await CreatureCmd.SetCurrentHp(e1, 500);
        foreach (var e in enemies.Skip(2))
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }

        // Ethereal removed on upgrade
        var baseCard = await ctx.AddCardToHand<StormTheFort>();
        Assert.IsTrue(baseCard.Keywords.Contains(CardKeyword.Ethereal), "Base StormTheFort must be Ethereal.");
        var upgCheck = ctx.Combat.CreateCard<StormTheFort>(ctx.Player);
        CardCmd.Upgrade(upgCheck);
        Assert.IsTrue(!upgCheck.Keywords.Contains(CardKeyword.Ethereal), "Upgraded StormTheFort+ must remove Ethereal.");

        // Non-lethal hit: deals 18, goes to Discard, no ExtraTurnPower
        await ctx.PlayCard(baseCard, e1);
        Assert.AreEqual(482, e1.CurrentHp, "Non-lethal StormTheFort must deal 18 damage.");
        Assert.AreEqual(PileType.Discard, baseCard.Pile?.Type, "Non-lethal StormTheFort must go to Discard.");
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<ExtraTurnPower>(),
            "Non-lethal StormTheFort must not grant ExtraTurnPower.");

        // Lethal hit: kills e0, grants ExtraTurnPower, Exhausts self
        var lethal = await ctx.AddCardToHand<StormTheFort>();
        await ctx.PlayCard(lethal, e0);
        Assert.IsTrue(!e0.IsAlive, "Lethal StormTheFort must kill e0.");
        Assert.AreEqual(1, ctx.Player.Creature.GetPowerAmount<ExtraTurnPower>(),
            "Lethal StormTheFort must grant 1 ExtraTurnPower.");
        Assert.AreEqual(PileType.Exhaust, lethal.Pile?.Type,
            "Lethal StormTheFort must be Exhausted.");

        // Linked trigger: deals 10 powered attack AoE to all living enemies and goes to Discard
        await ctx.ClearHand();
        var linked = await ctx.AddCardToHand<StormTheFort>();
        var living = ctx.Player.GetAllOpponents();
        var hpSumBefore = living.Sum(e => e.CurrentHp);
        await ctx.PlayCard(await ctx.AddCardToHand<Leeway>());
        Assert.AreEqual(10 * living.Count, hpSumBefore - living.Sum(e => e.CurrentHp),
            "Linked StormTheFort must deal 10 AoE damage to all living enemies.");
        Assert.AreEqual(PileType.Discard, linked.Pile?.Type,
            "Linked StormTheFort must go to Discard.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task AncientCardsChargeFormationAndMiraculousPauldrons(TestContext ctx)
    {
        var enemies = ctx.Combat.HittableEnemies.ToList();
        var e0 = enemies[0];
        await CreatureCmd.SetMaxHp(e0, 500);
        await CreatureCmd.SetCurrentHp(e0, 500);

        // 1. ChargeFormation via ArchaicTooth / ITranscendenceCard on SpearThrust
        var starter = ctx.Combat.CreateCard<SpearThrust>(ctx.Player);
        Assert.IsTrue(starter is ITranscendenceCard, "SpearThrust must implement ITranscendenceCard.");
        var archaic = ModelDb.Relic<ArchaicTooth>();
        var transformed = archaic.GetTranscendenceTransformedCard(starter);
        Assert.AreEqual(ModelDb.Card<ChargeFormation>().Id, transformed.Id,
            "ArchaicTooth must transform SpearThrust into ChargeFormation.");

        var cf = await ctx.AddCardToHand<ChargeFormation>();
        Assert.AreEqual(0, cf.EnergyCost.GetWithModifiers(CostModifiers.All), "ChargeFormation must cost 0.");
        var hpBefore = e0.CurrentHp;
        await ctx.PlayCard(cf, e0);
        Assert.AreEqual(3, e0.GetStandoffAmount(), "Base ChargeFormation must apply 3 Standoff.");
        // floor(15 * 1.75) = 26
        Assert.AreEqual(hpBefore - 26, e0.CurrentHp, "Base ChargeFormation must deal 15 * 1.75 = 26 damage.");

        var cfUpg = await ctx.AddCardToHand<ChargeFormation>();
        CardCmd.Upgrade(cfUpg);
        hpBefore = e0.CurrentHp;
        await ctx.PlayCard(cfUpg, e0);
        Assert.AreEqual(7, e0.GetStandoffAmount(), "Upgraded ChargeFormation+ must apply 4 Standoff.");
        // floor(18 * 1.75) = 31
        Assert.AreEqual(hpBefore - 31, e0.CurrentHp, "Upgraded ChargeFormation+ must deal 18 * 1.75 = 31 damage.");

        // 2. MiraculousPauldrons via DustyTome
        var mp = await ctx.AddCardToHand<MiraculousPauldrons>();
        Assert.IsTrue(!mp.Keywords.Contains(CardKeyword.Innate) && !mp.Keywords.Contains(CardKeyword.Retain),
            "Base MiraculousPauldrons must not have Innate or Retain.");
        var mpUpg = ctx.Combat.CreateCard<MiraculousPauldrons>(ctx.Player);
        CardCmd.Upgrade(mpUpg);
        Assert.IsTrue(mpUpg.Keywords.Contains(CardKeyword.Innate) && mpUpg.Keywords.Contains(CardKeyword.Retain),
            "Upgraded MiraculousPauldrons+ must have both Innate and Retain.");

        var dusty = (DustyTome)ModelDb.Relic<DustyTome>().ToMutable();
        dusty.SetupForPlayer(ctx.Player);
        Assert.AreEqual(ModelDb.Card<MiraculousPauldrons>().Id, dusty.AncientCard,
            "DustyTome must pick MiraculousPauldrons for SpearGuard.");

        // Verify cross-turn draw logic (and no self-draw when played)
        for (var i = 0; i < 15; i++)
            await CardPileCmd.AddGeneratedCardToCombat(ctx.Combat.CreateCard<DefendSpearGuard>(ctx.Player), PileType.Draw, ctx.Player);

        await ctx.ClearHand();
        await ctx.PlayCard(mp); // Power; must NOT self-draw
        Assert.AreEqual(0, ctx.Player.GetHand().Count,
            "Playing MiraculousPauldrons itself must not self-draw.");

        // Attack (different from Power) => draw 1
        await ctx.PlayCard(await ctx.AddCardToHand<StrikeSpearGuard>(), e0);
        Assert.AreEqual(1, ctx.Player.GetHand().Count,
            "Attack after Power must trigger MiraculousPauldrons draw 1.");

        // Attack (same type as Attack) => draw 0
        await ctx.ClearHand();
        await ctx.PlayCard(await ctx.AddCardToHand<StrikeSpearGuard>(), e0);
        Assert.AreEqual(0, ctx.Player.GetHand().Count,
            "Attack after Attack must not trigger MiraculousPauldrons.");

        // Advance to next turn; last card in combat was Attack!
        await ctx.AdvanceToNextPlayerTurn();
        await ctx.ClearHand();
        await ctx.PlayCard(await ctx.AddCardToHand<DefendSpearGuard>()); // Skill != last turn's Attack => draw 1
        Assert.AreEqual(1, ctx.Player.GetHand().Count,
            "First Skill on next turn after previous turn's Attack must trigger MiraculousPauldrons cross-turn draw 1.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public Task AllRelicsAndPotionsResolveLocalization(TestContext ctx)
    {
        var relics = ModelDb.RelicPool<SpearGuardRelicPool>().AllRelics.ToList();
        Assert.AreEqual(10, relics.Count, "SpearGuard should have 10 relics (1 starter + 9 new).");

        foreach (var relic in relics)
        {
            var title = relic.Title.GetFormattedText();
            var desc = relic.DynamicDescription.GetFormattedText();
            Assert.IsTrue(!string.IsNullOrEmpty(title) && !title.Contains(relic.Id.Entry),
                $"Title for {relic.Id.Entry} looks unresolved: '{title}'.");
            Assert.IsTrue(!string.IsNullOrEmpty(desc) && !desc.Contains(relic.Id.Entry),
                $"Description for {relic.Id.Entry} looks unresolved: '{desc}'.");
            Assert.IsTrue(!desc.Contains('{') && !desc.Contains('}'),
                $"Description for {relic.Id.Entry} contains unresolved braces: '{desc}'.");
            Assert.IsTrue(!relic.PackedIconPath.Contains("todo_relic"),
                $"Relic {relic.Id.Entry} is still falling back to todo_relic: '{relic.PackedIconPath}'.");
        }

        var potions = ModelDb.PotionPool<SpearGuardPotionPool>().AllPotions.ToList();
        Assert.AreEqual(3, potions.Count, "SpearGuard should have 3 potions.");

        foreach (var potion in potions)
        {
            var title = potion.Title.GetFormattedText();
            var desc = potion.DynamicDescription.GetFormattedText();
            Assert.IsTrue(!string.IsNullOrEmpty(title) && !title.Contains(potion.Id.Entry),
                $"Title for {potion.Id.Entry} looks unresolved: '{title}'.");
            Assert.IsTrue(!string.IsNullOrEmpty(desc) && !desc.Contains(potion.Id.Entry),
                $"Description for {potion.Id.Entry} looks unresolved: '{desc}'.");
            Assert.IsTrue(!desc.Contains('{') && !desc.Contains('}'),
                $"Description for {potion.Id.Entry} contains unresolved braces: '{desc}'.");
        }

        return Task.CompletedTask;
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task PermanentTenureTouchOfOrobasPlatingCounterAndHeal(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        Assert.IsTrue(TouchOfOrobas.RefinementUpgrades.TryGetValue(ModelDb.Relic<TarnishedMedal>().Id, out var upgraded)
                      && upgraded.Id == ModelDb.Relic<PermanentTenure>().Id,
            "TouchOfOrobas must upgrade TarnishedMedal into PermanentTenure.");

        var tenure = (PermanentTenure)ModelDb.Relic<PermanentTenure>().ToMutable();
        await RelicCmd.Obtain(tenure, ctx.Player);

        var plating = ctx.Player.Creature.GetPower<PlatingPower>();
        if (plating != null) await PowerCmd.Remove(plating);
        await tenure.AfterPlayerTurnStart(choice, ctx.Player);
        Assert.AreEqual(6, ctx.Player.Creature.GetPowerAmount<PlatingPower>(),
            "PermanentTenure must grant 6 Plating on turn 1.");

        await ctx.PlayCard(await ctx.AddCardToHand<DefendSpearGuard>());
        Assert.AreEqual(1, tenure.DisplayAmount, "PermanentTenure DisplayAmount must mirror cross-turn counter.");

        await CreatureCmd.SetCurrentHp(ctx.Player.Creature, ctx.Player.Creature.MaxHp - 20);
        var hpBefore = ctx.Player.Creature.CurrentHp;

        // Counter < 25 => heals 5 HP after snapshot + cleanup + victory
        await tenure.AfterCombatEnd(null!);
        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, -SpearGuardModel.GetCrossTurnPlayCount(ctx.Player));
        await tenure.AfterCombatVictory(null!);
        Assert.AreEqual(hpBefore + 5, ctx.Player.Creature.CurrentHp,
            "PermanentTenure must heal 5 HP when counter at combat end is < 25.");

        // Counter >= 25 => does NOT heal
        hpBefore = ctx.Player.Creature.CurrentHp;
        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, 25);
        await tenure.AfterCombatEnd(null!);
        await tenure.AfterCombatVictory(null!);
        Assert.AreEqual(hpBefore, ctx.Player.Creature.CurrentHp,
            "PermanentTenure must not heal when counter at combat end is >= 25.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task BlankLeaveSlipAndCrowTasselWork(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemies = ctx.Combat.HittableEnemies.ToList();
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }

        // CrowTassel: applying Standoff gives 3 Unpowered Block (ignores Dexterity)
        await PowerCmd.Apply<DexterityPower>(choice, ctx.Player.Creature, 5m, ctx.Player.Creature, null);
        var tassel = ModelDb.Relic<CrowTassel>().ToMutable();
        await RelicCmd.Obtain(tassel, ctx.Player);
        var blockBefore = ctx.Player.Creature.Block;
        await SpearGuardCmd.ApplyStandoff(choice, enemies[0], 1, ctx.Player.Creature, null);
        Assert.AreEqual(blockBefore + 3, ctx.Player.Creature.Block,
            "CrowTassel must grant 3 Unpowered Block (ignoring Dexterity) when applying Standoff.");

        // BlankLeaveSlip: turn end with <= 3 plays applies 1 Weak to ALL enemies
        var slip = ModelDb.Relic<BlankLeaveSlip>().ToMutable();
        await RelicCmd.Obtain(slip, ctx.Player);
        await ctx.PlayCard(await ctx.AddCardToHand<DefendSpearGuard>());
        await ctx.PlayCard(await ctx.AddCardToHand<DefendSpearGuard>());
        await ctx.PlayCard(await ctx.AddCardToHand<DefendSpearGuard>());
        await slip.AfterSideTurnEnd(choice, CombatSide.Player, [ctx.Player.Creature]);
        Assert.IsTrue(enemies.All(e => e.GetPowerAmount<WeakPower>() == 1),
            "BlankLeaveSlip must apply 1 Weak to all enemies when TurnPlayCount <= 3.");

        // 4 plays => does NOT apply additional Weak
        await ctx.PlayCard(await ctx.AddCardToHand<DefendSpearGuard>());
        await slip.AfterSideTurnEnd(choice, CombatSide.Player, [ctx.Player.Creature]);
        Assert.IsTrue(enemies.All(e => e.GetPowerAmount<WeakPower>() == 1),
            "BlankLeaveSlip must not trigger when TurnPlayCount > 3.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task SeedAlmanacGrantsWahMelodyAndAddsFoolCardReward(TestContext ctx)
    {
        Assert.IsTrue(!MelodyCmd.HasWahMelody(ctx.Player), "Player should not have Wah Melody before SeedAlmanac.");
        Assert.AreEqual(0, MelodyCmd.MelodyCount(ctx.Player), "MelodyCount should start at 0.");

        var almanac = ModelDb.Relic<SeedAlmanac>().ToMutable();
        await RelicCmd.Obtain(almanac, ctx.Player);

        Assert.IsTrue(MelodyCmd.HasWahMelody(ctx.Player), "SeedAlmanac must always grant Wah Melody.");
        Assert.AreEqual(1, MelodyCmd.MelodyCount(ctx.Player), "MelodyCount must be 1 with SeedAlmanac.");

        // Encounter reward adds 1 Fool card
        var rewardList = new List<CardCreationResult>();
        var encounterOpts = new CardCreationOptions(
            [ModelDb.CardPool<SpearGuardCardPool>()],
            CardCreationSource.Encounter,
            CardRarityOddsType.RegularEncounter,
            null);
        Assert.IsTrue(almanac.TryModifyCardRewardOptions(ctx.Player, rewardList, encounterOpts),
            "SeedAlmanac must modify encounter card rewards.");
        Assert.AreEqual(1, rewardList.Count, "SeedAlmanac must add 1 card option.");
        Assert.IsTrue(ModelDb.CardPool<FoolCardPool>().AllCards.Any(c => c.Id == rewardList[0].Card.Id),
            "SeedAlmanac added card must come from FoolCardPool.");

        // Shop source must NOT trigger
        var shopList = new List<CardCreationResult>();
        var shopOpts = new CardCreationOptions(
            [ModelDb.CardPool<SpearGuardCardPool>()],
            CardCreationSource.Shop,
            CardRarityOddsType.Shop,
            null);
        Assert.IsTrue(!almanac.TryModifyCardRewardOptions(ctx.Player, shopList, shopOpts),
            "SeedAlmanac must not modify Shop card options.");
        Assert.AreEqual(0, shopList.Count);
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task RepairManualAddsDefectPowerEveryThreeCombats(TestContext ctx)
    {
        var manual = (RepairManual)ModelDb.Relic<RepairManual>().ToMutable();
        await RelicCmd.Obtain(manual, ctx.Player);

        var encounterOpts = new CardCreationOptions(
            [ModelDb.CardPool<SpearGuardCardPool>()],
            CardCreationSource.Encounter,
            CardRarityOddsType.RegularEncounter,
            null);
        var rewards = new RewardsSet(ctx.Player, RunManager.Instance.RewardsSetSynchronizer);
        rewards.Rewards.Add(new CardReward(
            encounterOpts,
            3,
            ctx.Player,
            RunManager.Instance.PlayerChoiceSynchronizer,
            RunManager.Instance.CardSelectorStack));

        // Combat 1: counter -> 1, no extra card
        await manual.BeforeCombatRewardOffered(rewards, null!);
        Assert.AreEqual(1, manual.DisplayAmount);
        var list1 = new List<CardCreationResult>();
        Assert.IsTrue(!manual.TryModifyCardRewardOptions(ctx.Player, list1, encounterOpts),
            "RepairManual must not trigger on combat 1.");

        // Combat 2: counter -> 2, no extra card
        await manual.BeforeCombatRewardOffered(rewards, null!);
        Assert.AreEqual(2, manual.DisplayAmount);
        var list2 = new List<CardCreationResult>();
        Assert.IsTrue(!manual.TryModifyCardRewardOptions(ctx.Player, list2, encounterOpts),
            "RepairManual must not trigger on combat 2.");

        // Combat 3: counter -> 3 (display 0), adds 1 Defect Power card once
        await manual.BeforeCombatRewardOffered(rewards, null!);
        Assert.AreEqual(0, manual.DisplayAmount);
        var list3 = new List<CardCreationResult>();
        Assert.IsTrue(manual.TryModifyCardRewardOptions(ctx.Player, list3, encounterOpts),
            "RepairManual must trigger on combat 3.");
        Assert.AreEqual(1, list3.Count);
        Assert.AreEqual(CardType.Power, list3[0].Card.Type, "RepairManual added card must be a Power.");
        Assert.IsTrue(ModelDb.CardPool<DefectCardPool>().AllCards.Any(c => c.Id == list3[0].Card.Id),
            "RepairManual added card must come from DefectCardPool.");

        // Second call in same combat must NOT add another duplicate
        Assert.IsTrue(!manual.TryModifyCardRewardOptions(ctx.Player, list3, encounterOpts),
            "RepairManual must only add 1 Defect Power per triggering combat.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task MithrilSpearheadGrantsStretchPerHitOnStandoff(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemies = ctx.Combat.HittableEnemies.ToList();
        var e0 = enemies[0];
        var e1 = enemies[1];
        await CreatureCmd.SetMaxHp(e0, 500);
        await CreatureCmd.SetCurrentHp(e0, 500);
        await CreatureCmd.SetMaxHp(e1, 1);
        await CreatureCmd.SetCurrentHp(e1, 1);

        var spearhead = ModelDb.Relic<MithrilSpearhead>().ToMutable();
        await RelicCmd.Obtain(spearhead, ctx.Player);

        // Non-Standoff enemy -> 0 Stretch
        await ctx.PlayCard(await ctx.AddCardToHand<StrikeSpearGuard>(), e0);
        Assert.AreEqual(0, ctx.Player.Creature.GetPowerAmount<StretchPower>(),
            "MithrilSpearhead must not trigger on non-Standoff enemies.");

        // Standoff enemy hit by 4-hit InterceptingPalm -> 4 * 2 = 8 Stretch
        await SpearGuardCmd.ApplyStandoff(choice, e0, 1, ctx.Player.Creature, null);
        await ctx.PlayCard(await ctx.AddCardToHand<InterceptingPalm>(), e0);
        Assert.AreEqual(8, ctx.Player.Creature.GetPowerAmount<StretchPower>(),
            "MithrilSpearhead must grant 2 Stretch per hit on Standoff enemy (4 hits = 8).");

        // Lethal hit on 1 HP Standoff enemy must still trigger (+2 -> 10)
        await SpearGuardCmd.ApplyStandoff(choice, e1, 1, ctx.Player.Creature, null);
        await ctx.PlayCard(await ctx.AddCardToHand<StrikeSpearGuard>(), e1);
        Assert.IsTrue(!e1.IsAlive, "Precondition: e1 should be killed.");
        Assert.AreEqual(10, ctx.Player.Creature.GetPowerAmount<StretchPower>(),
            "MithrilSpearhead must trigger on lethal hit before death removes Standoff.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task PayCardAndRegeneratingGauntletsSnapshotBeforeCleanup(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var payCard = ModelDb.Relic<PayCard>().ToMutable();
        var gauntlets = ModelDb.Relic<RegeneratingGauntlets>().ToMutable();
        await RelicCmd.Obtain(payCard, ctx.Player);
        await RelicCmd.Obtain(gauntlets, ctx.Player);

        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, 10 - ctx.Player.GetCrossTurnPlayCount());
        var plating = ctx.Player.Creature.GetPower<PlatingPower>()!;
        await PowerCmd.ModifyAmount(choice, plating, 3m, ctx.Player.Creature, null); // 4 -> 7
        await CreatureCmd.SetCurrentHp(ctx.Player.Creature, ctx.Player.Creature.MaxHp - 20);
        var goldBefore = ctx.Player.Gold;
        var hpBefore = ctx.Player.Creature.CurrentHp;

        // Snapshot in AfterCombatEnd, then wipe Plating and Counter (simulating Player.AfterCombatEnd)
        await payCard.AfterCombatEnd(null!);
        await gauntlets.AfterCombatEnd(null!);
        await PowerCmd.Remove(ctx.Player.Creature.GetPower<PlatingPower>()!);
        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, -SpearGuardModel.GetCrossTurnPlayCount(ctx.Player));

        await payCard.AfterCombatVictory(null!);
        await gauntlets.AfterCombatVictory(null!);

        Assert.AreEqual(goldBefore + 10, ctx.Player.Gold,
            "PayCard must grant snapshotted Gold equal to cross-turn counter.");
        Assert.AreEqual(hpBefore + 7, ctx.Player.Creature.CurrentHp,
            "RegeneratingGauntlets must heal snapshotted Plating amount.");

        // Verify PayCard 25 Gold cap
        goldBefore = ctx.Player.Gold;
        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, 40);
        await payCard.AfterCombatEnd(null!);
        await payCard.AfterCombatVictory(null!);
        Assert.AreEqual(goldBefore + 25, ctx.Player.Gold,
            "PayCard must cap Gold reward at 25.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task PennantGrantsLinkedDrawTwoAtCombatStart(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var pennant = ModelDb.Relic<Pennant>().ToMutable();
        await RelicCmd.Obtain(pennant, ctx.Player);

        for (var i = 0; i < 5; i++)
            await CardPileCmd.AddGeneratedCardToCombat(ctx.Combat.CreateCard<DefendSpearGuard>(ctx.Player), PileType.Draw, ctx.Player);

        await ctx.ClearHand();
        var strike = await ctx.AddCardToHand<StrikeSpearGuard>();
        var leeway = await ctx.AddCardToHand<Leeway>();
        await pennant.AfterPlayerTurnStart(choice, ctx.Player);

        Assert.IsTrue(strike.Keywords.Contains(SpearGuardKeywords.Linked),
            "Pennant must grant Linked keyword to selected non-Linked card.");
        Assert.AreEqual(2, SpearGuardModel.GetGrantedLinkedDraw(strike),
            "Pennant must grant Linked Draw 2.");

        await ctx.PlayCard(leeway);
        Assert.AreEqual(2, ctx.Player.GetHand().Count,
            "Triggering Pennant-granted Linked card must draw 2 cards.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task SpearGuardPotionsWork(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemy = ctx.Combat.HittableEnemies.First();

        // StandoffPotion: applies 3 Standoff
        var standoffPot = ModelDb.Potion<StandoffPotion>().ToMutable();
        await PotionCmd.TryToProcure(standoffPot, ctx.Player);
        await standoffPot.OnUseWrapper(choice, enemy);
        Assert.AreEqual(3, enemy.GetStandoffAmount(), "StandoffPotion must apply 3 Standoff.");

        // MelatoninPotion: adds 1 Linked card with 0 cost this combat
        await ctx.ClearHand();
        var melatonin = ModelDb.Potion<MelatoninPotion>().ToMutable();
        await PotionCmd.TryToProcure(melatonin, ctx.Player);
        await melatonin.OnUseWrapper(choice, ctx.Player.Creature);
        var addedLinked = ctx.Player.GetHand().FirstOrDefault(c => c.Keywords.Contains(SpearGuardKeywords.Linked));
        Assert.IsTrue(addedLinked != null, "MelatoninPotion must add a Linked card to hand.");
        Assert.AreEqual(0, addedLinked!.EnergyCost.GetWithModifiers(CostModifiers.All),
            "MelatoninPotion card must cost 0 this combat.");

        // TonicWinePotion: gains 2x counter Unpowered Block + 1 Blur
        SpearGuardModel.ModifyCrossTurnPlayCount(ctx.Player, 7 - ctx.Player.GetCrossTurnPlayCount());
        var blockBefore = ctx.Player.Creature.Block;
        var wine = ModelDb.Potion<TonicWinePotion>().ToMutable();
        await PotionCmd.TryToProcure(wine, ctx.Player);
        await wine.OnUseWrapper(choice, ctx.Player.Creature);
        Assert.AreEqual(blockBefore + 14, ctx.Player.Creature.Block,
            "TonicWinePotion with counter 7 must gain 14 Block.");
        Assert.AreEqual(1, ctx.Player.Creature.GetPowerAmount<BlurPower>(),
            "TonicWinePotion must grant 1 BlurPower.");
    }

    [CardTest(typeof(Character.SpearGuard), typeof(CorpseSlugsNormal))]
    public async Task StepForwardDealsDamageIncreasesCounterAndRetrievesOnShuffle(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        // Base: 2C, Retrieve, deals 14 damage, increases counter by 3 (+1 for playing = +4)
        await ctx.ClearHand();
        var baseCard = await ctx.AddCardToHand<StepForward>();
        Assert.AreEqual(2, baseCard.EnergyCost.GetWithModifiers(CostModifiers.All));
        Assert.IsTrue(baseCard.Keywords.Contains(SpearGuardKeywords.Retrieve),
            "StepForward must have the Retrieve keyword.");

        var hpBefore = enemy.CurrentHp;
        var counterBefore = ctx.Player.GetCrossTurnPlayCount();
        await ctx.PlayCard(baseCard, enemy);
        Assert.AreEqual(hpBefore - 14, enemy.CurrentHp,
            "Base StepForward must deal 14 damage.");
        Assert.AreEqual(counterBefore + 4, ctx.Player.GetCrossTurnPlayCount(),
            "Base StepForward must increase counter by 1 (play) + 3 (effect) = 4.");

        // Upgraded: 2C, Retrieve, deals 18 damage, increases counter by 4 (+1 for playing = +5)
        var upgCard = await ctx.AddCardToHand<StepForward>();
        CardCmd.Upgrade(upgCard);
        Assert.AreEqual(2, upgCard.EnergyCost.GetWithModifiers(CostModifiers.All));
        Assert.IsTrue(upgCard.Keywords.Contains(SpearGuardKeywords.Retrieve),
            "Upgraded StepForward+ must keep the Retrieve keyword.");

        hpBefore = enemy.CurrentHp;
        counterBefore = ctx.Player.GetCrossTurnPlayCount();
        await ctx.PlayCard(upgCard, enemy);
        Assert.AreEqual(hpBefore - 18, enemy.CurrentHp,
            "Upgraded StepForward+ must deal 18 damage.");
        Assert.AreEqual(counterBefore + 5, ctx.Player.GetCrossTurnPlayCount(),
            "Upgraded StepForward+ must increase counter by 1 (play) + 4 (effect) = 5.");

        // Retrieve moves StepForward from discard to hand on shuffle
        await ctx.ClearHand();
        var drawCards = ctx.Player.GetDrawPile().ToList();
        if (drawCards.Count > 0)
            await CardPileCmd.Add(drawCards, PileType.Discard);
        Assert.AreEqual(PileType.Discard, baseCard.Pile?.Type,
            "Precondition: played StepForward must be in discard pile.");

        await CardPileCmd.ShuffleIfNecessary(choice, ctx.Player);
        Assert.AreEqual(PileType.Hand, baseCard.Pile?.Type,
            "StepForward with Retrieve must move to hand upon shuffle.");
    }

    [CardTest(typeof(Ironclad), typeof(CorpseSlugsNormal))]
    public async Task StandoffOnlyAffectsSpearGuardNotOtherCharacters(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemies = ctx.Combat.HittableEnemies.ToList();
        var enemyA = enemies[0];
        var enemyB = enemies[1];
        foreach (var e in enemies)
        {
            await CreatureCmd.SetMaxHp(e, 500);
            await CreatureCmd.SetCurrentHp(e, 500);
        }

        await SpearGuardCmd.ApplyStandoff(choice, enemyA, 2, ctx.Player.Creature, null);
        Assert.IsTrue(enemyA.HasStandoff(), "Enemy A should have Standoff.");
        Assert.IsTrue(!enemyB.HasStandoff(), "Enemy B should not have Standoff.");

        var ironcladToA = Hook.ModifyDamage(
            ctx.Player.RunState, ctx.Combat, enemyA, ctx.Player.Creature,
            10m, ValueProp.Move, null, null, ModifyDamageHookType.All, CardPreviewMode.None, out _);
        Assert.AreEqual(10m, ironcladToA,
            "Non-SpearGuard character (Ironclad) must NOT gain Standoff +75% damage bonus.");

        var bToIronclad = Hook.ModifyDamage(
            ctx.Player.RunState, ctx.Combat, ctx.Player.Creature, enemyB,
            10m, ValueProp.Move, null, null, ModifyDamageHookType.All, CardPreviewMode.None, out _);
        Assert.AreEqual(10m, bToIronclad,
            "Non-SpearGuard character (Ironclad) must NOT take non-Standoff enemy +75% penalty.");
    }

    [CardTest(typeof(Ironclad), typeof(CorpseSlugsNormal))]
    public async Task GlobalCautiousAndRetrieveWorkForVanillaIroncladAndUnifyAcrossMods(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 500);
        await CreatureCmd.SetCurrentHp(enemy, 500);

        // Cross-mod canonical enum unification check across all loaded workspace mods
        var cautiousValues = new List<(string Mod, CardKeyword Value)>();
        var retrieveValues = new List<(string Mod, CardKeyword Value)>();
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            var kwType = asm.GetType("SpearGuard.Code.Keywords.SpearGuardKeywords")
                         ?? asm.GetType("LoneSwordKnight.Code.Keywords.LoneSwordKeywords")
                         ?? asm.GetType("ShoreMagician.Code.Keywords.ShoreMagicianKeywords");
            if (kwType == null)
                continue;

            if (kwType.GetField("Cautious")?.GetValue(null) is CardKeyword c)
                cautiousValues.Add((kwType.Name, c));
            if (kwType.GetField("Retrieve")?.GetValue(null) is CardKeyword r)
                retrieveValues.Add((kwType.Name, r));
        }

        Assert.IsTrue(cautiousValues.Count >= 1, "At least SpearGuardKeywords.Cautious must be registered.");
        Assert.IsTrue(retrieveValues.Count >= 1, "At least SpearGuardKeywords.Retrieve must be registered.");
        Assert.IsTrue(cautiousValues.All(x => x.Value == cautiousValues[0].Value),
            $"All loaded mods must share one canonical Cautious CardKeyword value: {string.Join(", ", cautiousValues.Select(x => $"{x.Mod}={x.Value}"))}");
        Assert.IsTrue(retrieveValues.All(x => x.Value == retrieveValues[0].Value),
            $"All loaded mods must share one canonical Retrieve CardKeyword value: {string.Join(", ", retrieveValues.Select(x => $"{x.Mod}={x.Value}"))}");

        // Cautious on vanilla Ironclad: max 1 manual play/turn, AutoPlay allowed, resets next turn
        await ctx.ClearHand();
        var c1 = await ctx.AddCardToHand<DefendIronclad>();
        var c2 = await ctx.AddCardToHand<DefendIronclad>();
        var c3 = await ctx.AddCardToHand<DefendIronclad>();
        c1.EnergyCost.SetThisCombat(0, false);
        c2.EnergyCost.SetThisCombat(0, false);
        c3.EnergyCost.SetThisCombat(0, false);
        c1.AddKeyword(SpearGuardKeywords.Cautious);
        c2.AddKeyword(SpearGuardKeywords.Cautious);
        c3.AddKeyword(SpearGuardKeywords.Cautious);

        Assert.IsTrue(c1.CanPlay(), "First Cautious card on Ironclad must be playable.");
        await ctx.PlayCardManually(c1);
        Assert.IsTrue(!c2.CanPlay(), "Second Cautious card on Ironclad must be blocked in the same turn.");

        var blockBeforeAuto = ctx.Player.Creature.Block;
        await ctx.PlayCard(c3);
        Assert.IsTrue(ctx.Player.Creature.Block > blockBeforeAuto,
            "AutoPlay of a Cautious card on Ironclad must bypass the manual play limit.");

        await ctx.AdvanceToNextPlayerTurn();
        Assert.IsTrue(c2.CanPlay(), "Cautious restriction must reset at start of next turn.");

        // Retrieve on vanilla Ironclad: moves to hand on shuffle
        await ctx.ClearHand();
        var drawCards = ctx.Player.GetDrawPile().ToList();
        if (drawCards.Count > 0)
            await CardPileCmd.Add(drawCards, PileType.Discard);
        var retrieveCard = await ctx.AddCardToDiscard<StrikeIronclad>();
        retrieveCard.AddKeyword(SpearGuardKeywords.Retrieve);

        await CardPileCmd.ShuffleIfNecessary(choice, ctx.Player);
        Assert.AreEqual(PileType.Hand, retrieveCard.Pile?.Type,
            "Retrieve card on Ironclad must move directly to hand upon shuffle.");
    }
}
