using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace LoneSwordKnight.Code.Keywords;

public static class LoneSwordKeywords
{
    [CustomEnum("CAUTIOUS")]
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Cautious;

    [CustomEnum("RETRIEVE")]
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Retrieve;
}
