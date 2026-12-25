using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 钢铁形态+：回合结束时，所有敌人各受到等于你当前格挡值的伤害。
/// </summary>
public sealed class SteelFormPlusPower : SpearGuardPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnEndLate(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player
            || !participants.Contains(Owner)
            || !Owner.IsAlive
            || CombatManager.Instance.IsOverOrEnding
            || Amount <= 0
            || Owner.Block <= 0)
            return;

        var enemies = Owner.CombatState?.HittableEnemies.Where(e => e.IsAlive).ToList();
        if (enemies is not { Count: > 0 })
            return;

        Flash();
        await CreatureCmd.Damage(choiceContext, enemies, Owner.Block * Amount, ValueProp.Unpowered, Owner);
    }
}
