using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 势如破竹：每当你击杀一名敌人时，进入双手姿态。
/// </summary>
public sealed class UnstoppablePower : LoneSwordPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<TwoHandedStancePower>()];

    public override async Task AfterDamageGiven(
        PlayerChoiceContext choiceContext,
        Creature? dealer,
        DamageResult result,
        ValueProp props,
        Creature target,
        CardModel? cardSource)
    {
        if (!result.WasTargetKilled
            || !target.IsEnemy
            || Owner.Player == null
            || CombatManager.Instance.IsOverOrEnding)
            return;

        if (dealer != Owner && dealer?.PetOwner?.Creature != Owner)
            return;

        var guardCard = cardSource != null
            && cardSource.Owner?.Creature == Owner
            && cardSource.Pile?.Type == PileType.Play
            ? cardSource
            : null;

        Flash();
        await LoneSwordCmd.EnterStance(
            choiceContext,
            Owner.Player,
            StanceType.TwoHanded,
            guardCard,
            preserveBoostIfAlreadyInStance: true);
    }
}
