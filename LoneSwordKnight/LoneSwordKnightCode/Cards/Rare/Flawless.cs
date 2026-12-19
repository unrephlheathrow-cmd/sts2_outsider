using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 无瑕：2费，进入正手，获得14→17点格挡。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class Flawless : LoneSwordCardModel
{
    public Flawless() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        WithBlock(14, 3);
        WithTips(_ => [HoverTipFactory.FromPower<ForehandStancePower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await LoneSwordCmd.EnterStance(choiceContext, Owner, StanceType.Forehand, this, cardPlay.PlayIndex);
        await CommonActions.CardBlock(this, cardPlay);
    }
}
