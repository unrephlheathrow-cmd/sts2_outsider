using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Commands;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 记住你了：记录本回合攻击过你的敌人（去重），下回合开始时各给予 {Amount} 层对峙。
/// </summary>
public sealed class RememberYouPower : SpearGuardPowerModel
{
    private readonly HashSet<Creature> _attackers = [];

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<StandoffPower>()];

    public override Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (target == Owner
            && Owner.IsAlive
            && !CombatManager.Instance.IsOverOrEnding
            && Amount > 0
            && props.IsPoweredAttack()
            && dealer is { IsEnemy: true })
        {
            _attackers.Add(dealer);
        }

        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner || !Owner.IsAlive || CombatManager.Instance.IsOverOrEnding)
            return;

        var targets = _attackers.Where(e => e.IsAlive).ToList();
        _attackers.Clear();

        if (targets.Count > 0)
        {
            Flash();
            foreach (var enemy in targets)
                await SpearGuardCmd.ApplyStandoff(choiceContext, enemy, Amount, Owner, null);
        }

        await PowerCmd.Remove(this);
    }
}
