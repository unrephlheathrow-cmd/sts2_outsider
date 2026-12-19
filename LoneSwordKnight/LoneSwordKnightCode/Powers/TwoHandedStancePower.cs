using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 双手姿态：进入后的第一张牌打击/格挡效果翻倍（只影响这两个效果），触发后状态消失（回归默认状态，算作状态变化）。
/// </summary>
public sealed class TwoHandedStancePower : StancePowerBase
{
    public override StanceType Stance => StanceType.TwoHanded;

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (dealer != Owner || cardSource == null || !props.IsPoweredAttack())
            return 1m;

        if (cardPlay != null && ShouldSkipBoost(cardPlay))
            return 1m;

        return 2m;
    }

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

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner?.Creature != Owner)
            return;

        if (!cardPlay.IsLastInSeries)
            return;

        if (ShouldKeepAfterPlay(cardPlay))
        {
            ClearEnteredGuardsIfMatches(cardPlay);
            return;
        }

        if (Owner.Player is { } player)
        {
            Flash();
            await LoneSwordCmd.ExitStance(choiceContext, player, cardPlay.Card);
        }
    }
}
