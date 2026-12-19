using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 凌厉：2C，打10→13，目标有标记时伤害翻倍，正手时多造成一段伤害。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class FierceEdge : LoneSwordCardModel
{
    public FierceEdge() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithDamage(10, 3);
        WithTips(_ =>
        [
            HoverTipFactory.FromPower<MarkPower>(),
            HoverTipFactory.FromPower<ForehandStancePower>()
        ]);
    }

    protected override bool ShouldGlowGoldInternal =>
        Owner?.Creature.HasPower<ForehandStancePower>() == true
        || Owner?.GetAllOpponents().Any(e => e.GetMarkAmount() > 0) == true;

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (cardSource == this && props.IsPoweredAttack() && target != null && target.GetMarkAmount() > 0)
            return 2m;

        return 1m;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var hitCount = Owner.Creature.HasPower<ForehandStancePower>() ? 2 : 1;
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitCount(hitCount)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
}
