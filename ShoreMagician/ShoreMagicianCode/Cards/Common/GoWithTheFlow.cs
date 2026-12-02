using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using ShoreMagician.Code.Abstract;
using ShoreMagician.Code.Character;
using ShoreMagician.Code.Core;
using ShoreMagician.Code.Powers;

namespace ShoreMagician.Code.Cards.Common;

[Pool(typeof(ShoreMagicianCardPool))]
public sealed class GoWithTheFlow : ShoreMagicianCardModel
{
    public GoWithTheFlow() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithKeyword(CardKeyword.Retain, UpgradeType.Add);
        WithPower<GoWithTheFlowPower>(1, 0, false);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ShoreMagicianModel.DiscountTransformedCardsFromEarlierThisTurn(Owner, DynamicVars["GoWithTheFlowPower"].IntValue, this);
        await CommonActions.ApplySelf<GoWithTheFlowPower>(choiceContext, this);
    }
}
