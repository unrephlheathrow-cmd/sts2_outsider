using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Cards.Common;
using SpearGuard.Code.Cards.Uncommon;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 怨念：每回合你第一次对敌人施加负面效果时，给予目标 {Amount} 层对峙（群体负面优先给予意图攻击的敌人）。
/// </summary>
public sealed class GrudgePower : SpearGuardPowerModel
{
    private bool _triggeredThisTurn;
    private bool _isApplyingBonusStandoff;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<StandoffPower>()];

    public override Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side == CombatSide.Player && participants.Contains(Owner))
            _triggeredThisTurn = false;

        return Task.CompletedTask;
    }

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (_triggeredThisTurn
            || _isApplyingBonusStandoff
            || Amount <= 0
            || !Owner.IsAlive
            || CombatManager.Instance.IsOverOrEnding)
            return;

        if (applier != Owner || power.Owner is not { IsEnemy: true, IsAlive: true } debuffedEnemy)
            return;

        var isDebuff = (power.Type == PowerType.Debuff && amount > 0m)
            || (power.GetTypeForAmount(amount) == PowerType.Debuff && amount != 0m);
        if (!isDebuff)
            return;

        var isMultiTargetDebuff = cardSource?.TargetType == TargetType.AllEnemies
            || (Owner.Player is { } p
                && SpearGuardModel.GetTracker(p).IsResolvingLinked
                && cardSource is Leeway or ArmorBreakMastery);

        var target = debuffedEnemy;
        if (isMultiTargetDebuff && !IsIntendingToAttack(debuffedEnemy) && Owner.CombatState != null)
        {
            var attacker = Owner.CombatState.HittableEnemies.FirstOrDefault(e => e.IsAlive && IsIntendingToAttack(e));
            if (attacker != null)
                target = attacker;
        }

        _triggeredThisTurn = true;
        _isApplyingBonusStandoff = true;
        try
        {
            Flash();
            await SpearGuardCmd.ApplyStandoff(choiceContext, target, Amount, Owner, null);
        }
        finally
        {
            _isApplyingBonusStandoff = false;
        }
    }

    private static bool IsIntendingToAttack(Creature enemy) =>
        enemy.Monster?.NextMove?.Intents.Any(i => i.IntentType == IntentType.Attack || i is AttackIntent) == true;
}
