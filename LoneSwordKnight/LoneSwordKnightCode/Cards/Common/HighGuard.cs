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
/// 高位架势：1C，抽1→2，进入双手姿态。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class HighGuard : LoneSwordCardModel
{
    public HighGuard() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithCards(1, 1);
        WithTips(_ => [HoverTipFactory.FromPower<TwoHandedStancePower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);
        await LoneSwordCmd.EnterStance(choiceContext, Owner, StanceType.TwoHanded, this, cardPlay.PlayIndex);
    }
}
