using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Abstract;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 响应对齐：每当你对敌人施加对峙时，抽 {Amount} 张牌。
/// </summary>
public sealed class AlignedResponsePower : SpearGuardPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<StandoffPower>()];

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (power is StandoffPower
            && amount > 0m
            && applier == Owner
            && power.Owner is { IsEnemy: true }
            && Owner.IsAlive
            && !CombatManager.Instance.IsOverOrEnding
            && Amount > 0
            && Owner.Player is { } player)
        {
            Flash();
            await CardPileCmd.Draw(choiceContext, Amount, player);
        }
    }
}
