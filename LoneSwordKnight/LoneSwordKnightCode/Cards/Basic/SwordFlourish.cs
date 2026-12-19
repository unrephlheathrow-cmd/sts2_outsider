using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Basic;

/// <summary>
/// 挽剑：1C，防6→9，切换入侧手。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class SwordFlourish : LoneSwordCardModel
{
    public SwordFlourish() : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
        WithBlock(6, 3);
        WithTips(_ => [HoverTipFactory.FromPower<BackhandStancePower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardBlock(this, cardPlay);
        await LoneSwordCmd.EnterStance(choiceContext, Owner, StanceType.Backhand, this, cardPlay.PlayIndex);
    }
}
