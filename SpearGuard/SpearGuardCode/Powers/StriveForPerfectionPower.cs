using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 精益求精：每回合第 2 次触发连携时，获得 {Amount} 点能量（由 SpearGuardCmd.ResolveLockedLinkedCards 结算）。
/// </summary>
public sealed class StriveForPerfectionPower : SpearGuardPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(SpearGuardKeywords.Linked)];
}
