using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 一锤定音：打出前计数器为 5 的正倍数时，攻击牌伤害额外增加 {Amount}%。
/// </summary>
public sealed class DecisiveBlowPower : SpearGuardPowerModel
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
        if (dealer != Owner
            || !props.IsPoweredAttack()
            || cardSource is not { Type: CardType.Attack }
            || Amount <= 0
            || Owner.Player is not { } player)
            return 1m;

        var countBefore = SpearGuardModel.GetCrossTurnPlayCountBeforeCard(player, cardSource);
        return countBefore > 0 && countBefore % 5 == 0 ? 1m + Amount / 100m : 1m;
    }
}
