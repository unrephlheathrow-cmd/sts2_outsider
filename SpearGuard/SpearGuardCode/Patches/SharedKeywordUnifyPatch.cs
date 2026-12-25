using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Core;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Patches;

[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.Init))]
public static class SharedKeywordUnifyPatch
{
    [HarmonyPrefix]
    [HarmonyPriority(Priority.Low)]
    private static void Prefix()
    {
        SharedKeywordRuntime.RegisterAndUnifyMod(
            SpearGuardMainFile.ModId,
            SpearGuardKeywords.Cautious,
            v => SpearGuardKeywords.Cautious = v,
            SpearGuardKeywords.Retrieve,
            v => SpearGuardKeywords.Retrieve = v);
    }
}
