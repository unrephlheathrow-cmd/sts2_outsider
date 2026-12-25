using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 铁壁：3C，获得 16→19 点格挡；每有一名对峙敌人，耗能减 1。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class IronWall : SpearGuardCardModel
{
    public IronWall() : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        WithBlock(16, 3);
        WithTips(_ => [HoverTipFactory.FromPower<StandoffPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardBlock(this, cardPlay);
    }
}
