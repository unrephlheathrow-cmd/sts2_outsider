using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 锃亮：1C，获得8→10点格挡，本回合每受到一次攻击，下回合开始额外抽1张牌。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Gleaming : SpearGuardCardModel
{
    public Gleaming() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithBlock(8, 2);
        WithVar("DrawPerHit", 1);
        WithTips(_ => [HoverTipFactory.FromPower<DrawCardsNextTurnPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardBlock(this, cardPlay);
        await PowerCmd.Apply<GleamingPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["DrawPerHit"].IntValue,
            Owner.Creature,
            this);
    }
}
