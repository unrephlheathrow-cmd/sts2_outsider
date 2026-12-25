using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Keywords;

public static class SpearGuardKeywords
{
    [CustomEnum("LINKED")]
    [KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword Linked;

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
}
