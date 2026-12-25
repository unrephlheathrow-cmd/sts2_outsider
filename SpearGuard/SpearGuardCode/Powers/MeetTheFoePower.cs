using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 兵来将挡：回合结束时，若本回合打出不超过 4 张牌，获得 {Amount} 点格挡。
/// </summary>
public sealed class MeetTheFoePower : SpearGuardPowerModel
{
    public const int MaxPlays = 4;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player
            && participants.Contains(Owner)
            && Owner.IsAlive
            && !CombatManager.Instance.IsOverOrEnding
            && Amount > 0
            && Owner.Player is { } player
            && SpearGuardModel.GetTurnPlayCount(player) <= MaxPlays)
        {
            Flash();
            await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
        }
    }
}
