using BaseLib.Patches.Content;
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

    public static bool IsRetrieveKeyword(CardKeyword keyword)
    {
        if (keyword == Retrieve)
            return true;

        try
        {
            var entryKey = keyword.GetTitle().LocEntryKey;
            return string.Equals(entryKey, "RETRIEVE.title", StringComparison.OrdinalIgnoreCase)
                   || entryKey.EndsWith("-RETRIEVE.title", StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    public static bool HasRetrieve(this CardModel card) =>
        card.Keywords.Any(IsRetrieveKeyword);

    public static CardKeyword NormalizeForDistinctCount(CardKeyword keyword) =>
        IsRetrieveKeyword(keyword) ? Retrieve : keyword;
}
