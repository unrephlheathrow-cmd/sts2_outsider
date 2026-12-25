using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using SpearGuard.Code.Abstract;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 反侦察：没有对峙效果的敌人对你造成的攻击伤害增幅改为 25%（×1.25）。
/// </summary>
public sealed class CounterReconPower : SpearGuardPowerModel
{
    public const decimal ReducedStandoffPenaltyMultiplier = 1.25m;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<StandoffPower>()];
}
