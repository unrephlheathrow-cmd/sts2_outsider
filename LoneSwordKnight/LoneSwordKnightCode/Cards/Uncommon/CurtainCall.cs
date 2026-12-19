using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 谢幕：3C，奇巧，弃置所有手牌，对敌全体打18→24，并切换至侧手。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class CurtainCall : LoneSwordCardModel
{
    public CurtainCall() : base(3, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
    {
        WithKeywords(CardKeyword.Sly);
        WithDamage(18, 6);
        WithTips(_ => [HoverTipFactory.FromPower<BackhandStancePower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var toDiscard = Owner.GetHand().Where(c => c != this).ToList();
        if (toDiscard.Count > 0)
            await CardCmd.Discard(choiceContext, toDiscard);

        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        await LoneSwordCmd.EnterStance(choiceContext, Owner, StanceType.Backhand, this, cardPlay.PlayIndex);
    }
}
