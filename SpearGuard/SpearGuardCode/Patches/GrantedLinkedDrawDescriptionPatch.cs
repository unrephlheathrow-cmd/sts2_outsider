using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Patches;

/// <summary>
/// 为被「穿插动作」赋予连携抽牌效果的卡牌动态追加描述行。
/// </summary>
[HarmonyPatch(
    typeof(CardModel),
    nameof(CardModel.GetDescriptionForPile),
    [typeof(PileType), typeof(CardModel.DescriptionPreviewType), typeof(Creature)])]
public static class GrantedLinkedDrawDescriptionPatch
{
    [HarmonyPostfix]
    private static void Postfix(CardModel __instance, ref string __result)
    {
        if (SpearGuardModel.IsSimplified(__instance))
        {
            var prefix = new LocString("cards", "SPEARGUARD-SIMPLIFY.simplifiedPrefix").GetFormattedText();
            if (!__result.StartsWith(prefix, StringComparison.Ordinal))
                __result = string.IsNullOrEmpty(__result) ? prefix : $"{prefix}{__result}";
        }

        if (SpearGuardModel.GetGrantedLinkedDraw(__instance) <= 0)
            return;

        var suffix = new LocString("cards", "SPEARGUARD-INTERLACE.grantedLinkedSuffix").GetFormattedText();
        if (__result.EndsWith(suffix, StringComparison.Ordinal))
            return;

        __result = string.IsNullOrEmpty(__result) ? suffix : $"{__result}\n{suffix}";
    }
}
