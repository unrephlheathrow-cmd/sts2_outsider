using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 正手姿态：进入后的第一张攻击牌费用减一，触发后状态消失（回归默认状态，算作状态变化）。
/// </summary>
public sealed class ForehandStancePower : StancePowerBase
{
    public override StanceType Stance => StanceType.Forehand;

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        if (card.Owner?.Creature != Owner || card.Type != CardType.Attack || card.EnergyCost.CostsX || originalCost <= 0m)
        {
            modifiedCost = originalCost;
            return false;
        }

        modifiedCost = Math.Max(0m, originalCost - 1m);
        return true;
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

        if (cardPlay.Card.Type != CardType.Attack)
            return;

        if (Owner.Player is { } player)
        {
            Flash();
            await LoneSwordCmd.ExitStance(choiceContext, player, cardPlay.Card);
        }
    }
}
