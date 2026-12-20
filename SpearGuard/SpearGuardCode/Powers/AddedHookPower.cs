using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 加装钩：场上每有一名存活敌人，你的攻击额外造成 {Amount}% 伤害。
/// </summary>
public sealed class AddedHookPower : SpearGuardPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (dealer != Owner || !props.IsPoweredAttack() || Amount <= 0)
            return 1m;

        var enemyCount = Owner.CombatState?.HittableEnemies.Count(e => e.IsAlive) ?? 0;
        if (enemyCount <= 0)
            return 1m;

        return 1m + (Amount / 100m) * enemyCount;
    }
}
