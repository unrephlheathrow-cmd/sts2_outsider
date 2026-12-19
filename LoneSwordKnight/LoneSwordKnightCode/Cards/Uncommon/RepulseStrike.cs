using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 击退打击：1C，打10→13，对虚弱的敌人额外造成50%伤害。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class RepulseStrike : LoneSwordCardModel
{
    public RepulseStrike() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithDamage(10, 3);
        WithTags(CardTag.Strike);
        WithVar("BonusPercent", 50);
        WithTips(_ => [HoverTipFactory.FromPower<WeakPower>()]);
    }

    protected override bool ShouldGlowGoldInternal =>
        Owner?.GetAllOpponents().Any(e => e.HasPower<WeakPower>()) == true;

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (cardSource == this && props.IsPoweredAttack() && target != null && target.HasPower<WeakPower>())
            return 1m + DynamicVars["BonusPercent"].BaseValue / 100m;

        return 1m;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_blunt")
            .Execute(choiceContext);
    }
}
