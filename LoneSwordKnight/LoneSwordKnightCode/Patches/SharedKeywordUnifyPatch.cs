using HarmonyLib;
using LoneSwordKnight.Code.Core;
using LoneSwordKnight.Code.Keywords;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Patches;

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
public static class SharedKeywordUnifyPatch
{
    [HarmonyPrefix]
    [HarmonyPriority(Priority.Low)]
    private static void Prefix()
    {
        SharedKeywordRuntime.RegisterAndUnifyMod(
            LoneSwordKnightMainFile.ModId,
            LoneSwordKeywords.Cautious,
            v => LoneSwordKeywords.Cautious = v,
            LoneSwordKeywords.Retrieve,
            v => LoneSwordKeywords.Retrieve = v);
    }
}
