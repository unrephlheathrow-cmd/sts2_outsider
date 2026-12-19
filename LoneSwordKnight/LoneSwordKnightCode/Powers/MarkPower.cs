using LoneSwordKnight.Code.Abstract;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 标记：负面效果，计数可累加；被触发时对目标造成等于标记数值的伤害（可被格挡、不受能力影响），触发后清除标记。
/// </summary>
public sealed class MarkPower : LoneSwordPowerModel
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
}
