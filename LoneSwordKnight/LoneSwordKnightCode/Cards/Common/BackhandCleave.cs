using BaseLib.Abstracts;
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
/// 反手劈：1C，打6，防6，侧手时打出格挡翻倍，敲后带奇巧。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class BackhandCleave : LoneSwordCardModel
{
    public BackhandCleave() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithDamage(6);
        WithBlock(6);
        WithKeyword(CardKeyword.Sly, UpgradeType.Add);
        WithTips(_ => [HoverTipFactory.FromPower<BackhandStancePower>()]);
    }

    protected override bool ShouldGlowGoldInternal =>
        Owner?.Creature.HasPower<BackhandStancePower>() == true;

    public override decimal ModifyBlockMultiplicative(
        Creature target,
        decimal block,
        ValueProp props,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (cardSource == this && props.IsPoweredCardOrMonsterMoveBlock() && Owner?.Creature.HasPower<BackhandStancePower>() == true)
            return 2m;

        return 1m;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardBlock(this, cardPlay);
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
}
