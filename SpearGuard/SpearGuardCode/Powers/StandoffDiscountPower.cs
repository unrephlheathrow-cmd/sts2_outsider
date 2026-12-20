using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Abstract;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 枪杆势：你的下 {Amount} 张施加「对峙」的牌耗能减少 1 点。
/// </summary>
public sealed class StandoffDiscountPower : SpearGuardPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<StandoffPower>()];

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        if (card.Owner?.Creature != Owner
            || card is not IStandoffApplierCard
            || card.EnergyCost.CostsX
            || originalCost <= 0m
            || Amount <= 0)
        {
            modifiedCost = originalCost;
            return false;
        }

        modifiedCost = Math.Max(0m, originalCost - 1m);
        return true;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner?.Creature != Owner
            || !cardPlay.IsLastInSeries
            || cardPlay.Card is not IStandoffApplierCard
            || cardPlay.Card.EnergyCost.CostsX
            || cardPlay.Card.EnergyCost.GetWithModifiers(CostModifiers.Local) <= 0
            || Amount <= 0)
            return;

        Flash();
        await PowerCmd.Decrement(this);
    }
}
