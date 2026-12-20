using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Keywords;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Cards.Common;

/// <summary>
/// 花招：1C，谨慎，手牌中每有一张带有词条的牌，获得3→4点格挡。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class FlourishTricks : LoneSwordCardModel
{
    public FlourishTricks() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithKeywords(LoneSwordKeywords.Cautious);
        WithCalculatedBlock(0, 3, (card, _) => CountKeywordCardsInHand(card), ValueProp.Move, 0, 1);
    }

    private static decimal CountKeywordCardsInHand(CardModel card)
    {
        if (card.Owner == null || !card.IsInCombat)
            return 0m;

        var handCount = card.Owner.GetHand().Count(c => c.HasSpecialKeyword());
        // Keep preview (while in hand) and OnPlay (while in play pile) consistent by including self if self has keywords.
        if (card.Pile?.Type == PileType.Play && card.HasSpecialKeyword())
            handCount++;

        return handCount;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardBlock(this, DynamicVars.CalculatedBlock, cardPlay);
    }
}
