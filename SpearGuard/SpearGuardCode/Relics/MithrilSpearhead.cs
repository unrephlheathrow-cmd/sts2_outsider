using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Relics;

/// <summary>
/// 秘银枪头（稀有）：每段攻击命中带有「对峙」的敌人时，获得 2 点拉伸。
/// </summary>
[Pool(typeof(SpearGuardRelicPool))]
public sealed class MithrilSpearhead : SpearGuardRelicModel
{
    public const int StretchAmount = 2;

    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StandoffPower>(),
        HoverTipFactory.FromPower<StretchPower>()
    ];

    public override async Task AfterDamageGiven(
        PlayerChoiceContext choiceContext,
        Creature? dealer,
        DamageResult result,
        ValueProp props,
        Creature target,
        CardModel? cardSource)
    {
        if (Owner == null
            || dealer != Owner.Creature
            || !props.IsPoweredAttack()
            || !target.IsEnemy
            || !target.HasPower<StandoffPower>()
            || !Owner.Creature.IsAlive
            || CombatManager.Instance.IsOverOrEnding)
            return;

        Flash();
        await PowerCmd.Apply<StretchPower>(choiceContext, Owner.Creature, StretchAmount, Owner.Creature, null);
    }
}
