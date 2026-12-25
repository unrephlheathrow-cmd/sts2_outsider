using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;
using SpearGuard.Code.Extensions;

namespace SpearGuard.Code.Relics;

/// <summary>
/// 空白假条（普通）：回合结束时，若本回合打出不超过 3 张牌，给予所有敌人 1 层虚弱。
/// </summary>
[Pool(typeof(SpearGuardRelicPool))]
public sealed class BlankLeaveSlip : SpearGuardRelicModel
{
    public const int MaxPlays = 3;
    public const int WeakAmount = 1;

    public override RelicRarity Rarity => RelicRarity.Common;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<WeakPower>()];

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player
            || Owner == null
            || !participants.Contains(Owner.Creature)
            || !Owner.Creature.IsAlive
            || CombatManager.Instance.IsOverOrEnding
            || SpearGuardModel.GetTurnPlayCount(Owner) > MaxPlays)
            return;

        var opponents = Owner.GetAllOpponents();
        if (opponents.Count == 0)
            return;

        Flash();
        await PowerCmd.Apply<WeakPower>(choiceContext, opponents, WeakAmount, Owner.Creature, null);
    }
}
