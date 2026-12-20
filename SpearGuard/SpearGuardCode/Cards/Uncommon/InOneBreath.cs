using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 一鼓作气：1C，造成12→15点伤害。如果这是本回合第一张攻击牌，伤害翻倍。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class InOneBreath : SpearGuardCardModel
{
    public InOneBreath() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithDamage(12, 3);
    }

    protected override bool ShouldGlowGoldInternal =>
        Owner != null && IsInCombat && SpearGuardModel.IsFirstAttackThisTurn(Owner, this);

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (cardSource == this
            && props.IsPoweredAttack()
            && Owner != null
            && SpearGuardModel.IsFirstAttackThisTurn(Owner, this))
        {
            return 2m;
        }

        return 1m;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_heavy_blunt")
            .Execute(choiceContext);
    }
}
