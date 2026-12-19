using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 侧手姿态：进入后的第一次获得卡牌格挡翻倍，触发后状态消失（回归默认状态，算作状态变化）。
/// </summary>
public sealed class BackhandStancePower : StancePowerBase
{
    public override StanceType Stance => StanceType.Backhand;

    public override decimal ModifyBlockMultiplicative(
        Creature target,
        decimal block,
        ValueProp props,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (target != Owner || cardSource == null || !props.IsPoweredCardOrMonsterMoveBlock())
            return 1m;

        if (cardPlay != null && ShouldSkipBoost(cardPlay))
            return 1m;

        return 2m;
    }

    public override async Task AfterBlockGained(
        Creature creature,
        decimal amount,
        ValueProp props,
        CardModel? cardSource)
    {
        if (creature != Owner || cardSource == null || amount <= 0m || !props.IsPoweredCardOrMonsterMoveBlock())
            return;

        if (ReferenceEquals(SkipBoostCard, cardSource))
            return;

        if (Owner.Player is { } player)
        {
            Flash();
            await LoneSwordCmd.ExitStance(new BlockingPlayerChoiceContext(), player, cardSource);
        }
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.IsLastInSeries)
            ClearEnteredGuardsIfMatches(cardPlay);
        return Task.CompletedTask;
    }
}
