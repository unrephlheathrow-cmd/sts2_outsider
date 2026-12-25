using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 以眼还眼：本回合每受到 1 次攻击，下回合获得 {Amount} 点临时力量。
/// </summary>
public sealed class EyeForAnEyePower : SpearGuardPowerModel
{
    private int _pendingStrength;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<StrengthPower>()];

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
            _pendingStrength += Amount;
        }

        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner || !Owner.IsAlive || CombatManager.Instance.IsOverOrEnding)
            return;

        if (_pendingStrength > 0)
        {
            var grant = _pendingStrength;
            _pendingStrength = 0;
            Flash();
            await PowerCmd.Apply<FlexPotionPower>(choiceContext, Owner, grant, Owner, null);
        }

        await PowerCmd.Remove(this);
    }
}
