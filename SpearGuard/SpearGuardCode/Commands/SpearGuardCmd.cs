using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Core;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Keywords;
using SpearGuard.Code.Patches;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Commands;

/// <summary>
/// SpearGuard 核心机制唯一指令入口：对峙施加、空手施加、连携锁定派发。
/// </summary>
public static class SpearGuardCmd
{
    public static async Task ApplyStandoff(
        PlayerChoiceContext choiceContext,
        Creature target,
        int amount,
        Creature applier,
        CardModel? source)
    {
        if (!target.IsAlive || amount <= 0)
            return;

        await PowerCmd.Apply<StandoffPower>(choiceContext, target, amount, applier, source);
    }

    public static async Task ApplyUnarmed(
        PlayerChoiceContext choiceContext,
        Creature creature,
        int amount,
        CardModel? sourceCard)
    {
        if (!creature.IsAlive || amount <= 0)
            return;

        var hadUnarmedBefore = (creature.GetPower<UnarmedPower>()?.Amount ?? 0) > 0;
        var power = await PowerCmd.Apply<UnarmedPower>(choiceContext, creature, amount, creature, sourceCard);
        if (sourceCard != null && power != null)
        {
            if (!hadUnarmedBefore)
                power.MarkSkipCard(sourceCard);
            else
                power.ClearSkipCard(sourceCard);
        }
    }

    /// <summary>
    /// 按已锁定的手牌快照与优先级顺序结算连携：
    /// 不自触发，新抽上手的连携牌不参与本轮；正常弃置（可触发奇巧），不计入出牌数。
    /// </summary>
    public static async Task ResolveLockedLinkedCards(
        PlayerChoiceContext choiceContext,
        Player player,
        CardModel triggerSource,
        IReadOnlyList<CardModel> lockedTargets,
        bool isFirstLinkedCardPlayedThisTurn = false)
    {
        var tracker = SpearGuardModel.GetTracker(player);
        if (tracker.IsResolvingLinked)
            return;

        tracker.IsResolvingLinked = true;
        try
        {
            var activeTargets = lockedTargets
                .Where(c => !ReferenceEquals(c, triggerSource) && c.Pile?.Type == PileType.Hand)
                .ToList();

            var linkedCount = activeTargets.Count;
            if (linkedCount == 0)
                return;

            tracker.LinkedTriggerCountThisTurn++;

            if (isFirstLinkedCardPlayedThisTurn
                && !CombatManager.Instance.IsOverOrEnding
                && player.Creature.GetPower<InertiaPower>() is { Amount: > 0 } inertiaPower)
            {
                inertiaPower.Flash();
                await PowerCmd.Apply<FlexPotionPower>(
                    choiceContext,
                    player.Creature,
                    inertiaPower.Amount * linkedCount,
                    player.Creature,
                    null);
            }

            foreach (var card in activeTargets)
            {
                if (CombatManager.Instance.IsOverOrEnding)
                    break;

                if (card.Pile?.Type != PileType.Hand)
                    continue;

                tracker.TotalLinkedCardsTriggeredInCombat++;

                if (card is ILinkedCard linkedCard)
                    await linkedCard.OnLinkedTrigger(choiceContext, player, triggerSource, linkedCount);

                if (SpearGuardModel.IsSimplified(card) && !CombatManager.Instance.IsOverOrEnding)
                {
                    Creature? target = null;
                    var canExecute = true;
                    if (card.TargetType == TargetType.AnyEnemy)
                    {
                        var validEnemies = player.GetAllOpponents().Where(card.IsValidTarget).ToList();
                        if (validEnemies.Count == 0)
                            canExecute = false;
                        else
                            target = player.RunState.Rng.CombatTargets.NextItem(validEnemies);
                    }

                    if (canExecute)
                    {
                        var syntheticPlay = new CardPlay
                        {
                            Card = card,
                            Player = player,
                            Target = target,
                            ResultPile = PileType.Discard,
                            Resources = new ResourceInfo { EnergySpent = 0, EnergyValue = 0, StarsSpent = 0, StarValue = 0 },
                            IsAutoPlay = true,
                            PlayIndex = 0,
                            PlayCount = 1
                        };
                        card.CurrentTarget = target;
                        try
                        {
                            await SimplifyPatch.InvokeOriginalOnPlay(card, choiceContext, syntheticPlay);
                        }
                        finally
                        {
                            card.CurrentTarget = null;
                        }
                    }
                }

                var grantedDraw = SpearGuardModel.GetGrantedLinkedDraw(card);
                if (grantedDraw > 0 && !CombatManager.Instance.IsOverOrEnding)
                    await CardPileCmd.Draw(choiceContext, grantedDraw, player);

                if (!CombatManager.Instance.IsOverOrEnding
                    && player.Creature.GetPower<YearsOnWatchPower>() is { Amount: > 0 } watchPower)
                {
                    watchPower.Flash();
                    await CreatureCmd.GainBlock(player.Creature, watchPower.Amount, ValueProp.Unpowered, null);
                }

                if (CombatManager.Instance.IsOverOrEnding)
                    break;

                if (card.Pile?.Type == PileType.Hand)
                    await CardCmd.Discard(choiceContext, card);
            }

            if (!CombatManager.Instance.IsOverOrEnding
                && tracker.LinkedTriggerCountThisTurn == 2
                && player.Creature.GetPower<StriveForPerfectionPower>() is { Amount: > 0 } strivePower)
            {
                strivePower.Flash();
                await PlayerCmd.GainEnergy(strivePower.Amount, player);
            }
        }
        finally
        {
            tracker.IsResolvingLinked = false;
        }
    }

    public static async Task ResolveLinkedCardsInHand(
        PlayerChoiceContext choiceContext,
        Player player,
        CardModel triggerSource)
    {
        var snapshot = player.GetHand()
            .Where(c => !ReferenceEquals(c, triggerSource) && c.Keywords.Contains(SpearGuardKeywords.Linked))
            .Select((card, index) => (card, index, priority: (card as ILinkedCard)?.LinkedPriority ?? 0))
            .OrderByDescending(x => x.priority)
            .ThenBy(x => x.index)
            .Select(x => x.card)
            .ToList();

        await ResolveLockedLinkedCards(choiceContext, player, triggerSource, snapshot);
    }
}
