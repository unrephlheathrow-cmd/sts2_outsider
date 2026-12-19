using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Common;

/// <summary>
/// 铁门势：1C，防7→9，进入正手，抽1张牌。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class IronGateGuard : LoneSwordCardModel
{
    public IronGateGuard() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithBlock(7, 2);
        WithCards(1);
        WithTips(_ => [HoverTipFactory.FromPower<ForehandStancePower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardBlock(this, cardPlay);
        await LoneSwordCmd.EnterStance(choiceContext, Owner, StanceType.Forehand, this, cardPlay.PlayIndex);
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);
    }
}
