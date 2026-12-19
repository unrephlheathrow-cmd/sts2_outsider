using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Cards.Common;

/// <summary>
/// 正劈：1C，打10→12，正手时打出伤害翻倍。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class ForehandCleave : LoneSwordCardModel
{
    public ForehandCleave() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithDamage(10, 2);
        WithTips(_ => [HoverTipFactory.FromPower<ForehandStancePower>()]);
    }

    protected override bool ShouldGlowGoldInternal =>
        Owner?.Creature.HasPower<ForehandStancePower>() == true;

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (cardSource == this && props.IsPoweredAttack() && Owner?.Creature.HasPower<ForehandStancePower>() == true)
            return 2m;

        return 1m;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
}
