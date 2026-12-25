using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 惯性：回合首次打出连携牌时，每将触发 1 次效果先获得 {Amount} 点临时力量（由 SpearGuardCmd 结算）。
/// </summary>
public sealed class InertiaPower : SpearGuardPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(SpearGuardKeywords.Linked), HoverTipFactory.FromPower<StrengthPower>()];
}
