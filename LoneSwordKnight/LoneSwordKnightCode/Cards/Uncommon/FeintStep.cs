using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Keywords;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 游移：1C，寻回，手中每有一种词条，标记6→8。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class FeintStep : LoneSwordCardModel
{
    public FeintStep() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithKeywords(LoneSwordKeywords.Retrieve);
        WithCalculatedVar("CalculatedMark", 0, 6, (card, _) => CountDistinctKeywords(card), 0, 2);
        WithTips(_ => [HoverTipFactory.FromPower<MarkPower>()]);
    }

    private static decimal CountDistinctKeywords(CardModel card)
    {
        if (card.Owner == null || !card.IsInCombat)
            return 0m;

        var cards = card.Pile?.Type == PileType.Play
            ? card.Owner.GetHand().Append(card)
            : card.Owner.GetHand();

        return cards
            .SelectMany(c => c.Keywords)
            .Select(LoneSwordKeywords.NormalizeForDistinctCount)
            .Distinct()
            .Count();
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target == null)
            return;

        var distinctCount = (int)CountDistinctKeywords(this);
        var markPerType = DynamicVars["CalculatedMarkExtra"].IntValue;
        var totalMark = distinctCount * markPerType;
        if (totalMark > 0)
            await LoneSwordCmd.ApplyMark(choiceContext, cardPlay.Target, totalMark, Owner.Creature, this);
    }
}
