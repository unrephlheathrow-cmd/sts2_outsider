using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace SpearGuard.Code.Keywords;

public static class SpearGuardKeywords
{
    [CustomEnum("LINKED")]
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Linked;

    [CustomEnum("RETRIEVE")]
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Retrieve;
}
