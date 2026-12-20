using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 多年站岗：触发连携时，每触发 1 张牌获得 {Amount} 点格挡（由 SpearGuardCmd.ResolveLockedLinkedCards 结算）。
/// </summary>
public sealed class YearsOnWatchPower : SpearGuardPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(SpearGuardKeywords.Linked)];
}
