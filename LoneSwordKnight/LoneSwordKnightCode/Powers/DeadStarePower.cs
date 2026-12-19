using LoneSwordKnight.Code.Abstract;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 死盯：你施加标记时，额外施加 {Amount} 层。
/// </summary>
public sealed class DeadStarePower : LoneSwordPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<MarkPower>()];
}
