using LoneSwordKnight.Code.Abstract;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 巅峰形态：敌人的易伤、虚弱、中毒和标记始终保持为最高状态（触发也不会清空）。
/// </summary>
public sealed class GrandmasterFormPower : LoneSwordPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<VulnerablePower>(),
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<PoisonPower>(),
        HoverTipFactory.FromPower<MarkPower>()
    ];
}
