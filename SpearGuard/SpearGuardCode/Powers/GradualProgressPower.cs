using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 渐进：每有 15 点计数，回合开始时多抽 {Amount} 张牌。
/// </summary>
public sealed class GradualProgressPower : SpearGuardPowerModel
{
    public const int CounterStep = 15;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyHandDraw(Player player, decimal count)
    {
        if (player.Creature != Owner || Amount <= 0)
            return count;

        return count + (SpearGuardModel.GetCrossTurnPlayCount(player) / CounterStep) * Amount;
    }
}
