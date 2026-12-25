using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using ShoreMagician.Code.Core;
using ShoreMagician.Code.Keywords;

namespace ShoreMagician.Code.Patches;

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
public static class SharedKeywordUnifyPatch
{
    [HarmonyPrefix]
    [HarmonyPriority(Priority.Low)]
    private static void Prefix()
    {
        SharedKeywordRuntime.RegisterAndUnifyMod(
            ShoreMagicianMainFile.ModId,
            ShoreMagicianKeywords.Cautious,
            v => ShoreMagicianKeywords.Cautious = v,
            ShoreMagicianKeywords.Retrieve,
            v => ShoreMagicianKeywords.Retrieve = v);
    }
}
