using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 藏拙+：回合结束时，若本回合打出不超过 4 张牌，下回合开始时额外抽 {Amount} 张牌。
/// </summary>
public sealed class ConcealStrengthPlusPower : SpearGuardPowerModel
{
    public const int MaxPlays = 4;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<DrawCardsNextTurnPower>()];

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player
            || !participants.Contains(Owner)
            || !Owner.IsAlive
            || CombatManager.Instance.IsOverOrEnding
            || Amount <= 0
            || Owner.Player is not { } player)
            return;

        if (SpearGuardModel.GetTurnPlayCount(player) <= MaxPlays)
        {
            Flash();
            await PowerCmd.Apply<DrawCardsNextTurnPower>(choiceContext, Owner, Amount, Owner, null);
        }
    }
}
