using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 对峙：负面状态，可叠层，回合结束减 1 层（类似易伤/虚弱）。
/// 受到的攻击伤害 +75%；只要场上仍存在任意存活且带有对峙的敌人，
/// 其他没有对峙标记的敌人对你造成的攻击伤害 +75%（由 SpearGuardModel 结算）。
/// </summary>
public sealed class StandoffPower : SpearGuardPowerModel
{
    public const decimal DamageMultiplier = 1.75m;

    private bool _skipNextTick;

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if (Owner.CombatState?.CurrentSide == Owner.Side)
            _skipNextTick = true;

        return Task.CompletedTask;
    }

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (target != Owner || !props.IsPoweredAttack() || Amount <= 0)
            return 1m;

        return DamageMultiplier;
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != Owner.Side || !participants.Contains(Owner))
            return;

        if (_skipNextTick)
        {
            _skipNextTick = false;
            return;
        }

        await PowerCmd.Decrement(this);
    }
}
