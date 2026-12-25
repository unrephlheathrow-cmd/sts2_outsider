using BaseLib.Patches.Content;
using LoneSwordKnight.Code.Core;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Keywords;

public static class LoneSwordKeywords
{
    [CustomEnum("CAUTIOUS")]
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Cautious;

    [CustomEnum("RETRIEVE")]
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Retrieve;

    public static bool IsCautiousKeyword(CardKeyword keyword) =>
        SharedKeywordRuntime.IsCautiousKeyword(keyword, Cautious);

    public static bool HasCautious(this CardModel card) =>
        SharedKeywordRuntime.HasCautious(card, Cautious);

    public static bool IsRetrieveKeyword(CardKeyword keyword) =>
        SharedKeywordRuntime.IsRetrieveKeyword(keyword, Retrieve);

    public static bool HasRetrieve(this CardModel card) =>
        SharedKeywordRuntime.HasRetrieve(card, Retrieve);

    public static CardKeyword NormalizeForDistinctCount(CardKeyword keyword)
    {
        if (IsRetrieveKeyword(keyword))
            return Retrieve;
        if (IsCautiousKeyword(keyword))
            return Cautious;
        return keyword;
    }
}
