using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Cards.Token;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 失衡打击：1C，打9→12，侧手时：将一张“破绽”加入手牌。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class OffBalanceStrike : LoneSwordCardModel
{
    public OffBalanceStrike() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithDamage(9, 3);
        WithTags(CardTag.Strike);
        WithTips(_ =>
        [
            HoverTipFactory.FromPower<BackhandStancePower>(),
            HoverTipFactory.FromCard<Flaw>()
        ]);
    }

    protected override bool ShouldGlowGoldInternal =>
        Owner?.Creature.HasPower<BackhandStancePower>() == true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var inBackhand = Owner.Creature.HasPower<BackhandStancePower>();

        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        if (inBackhand && CombatState != null)
        {
            var flaw = CombatState.CreateCard<Flaw>(Owner);
            await CardPileCmd.AddGeneratedCardToCombat(flaw, PileType.Hand, Owner, CardPilePosition.Bottom);
        }
    }
}
