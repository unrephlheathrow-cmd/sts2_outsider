using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SpearGuard.Code.Relics;

namespace SpearGuard.Code.Patches;

[HarmonyPatch]
public static class RelicMechanicsPatch
{
    [HarmonyPatch(typeof(TouchOfOrobas), nameof(TouchOfOrobas.RefinementUpgrades), MethodType.Getter)]
    [HarmonyPostfix]
    public static void TouchOfOrobasRefinementUpgradesPostfix(Dictionary<ModelId, RelicModel> __result)
    {
        __result[ModelDb.Relic<TarnishedMedal>().Id] = ModelDb.Relic<PermanentTenure>();
    }

    [HarmonyPatch(typeof(MelodyCmd), nameof(MelodyCmd.Walk))]
    [HarmonyPostfix]
    public static void SeedAlmanacWahMelodyPostfix(Player player, ref MelodyCmd.MelodyWalk __result)
    {
        if (player.GetRelic<SeedAlmanac>() == null || __result.Held.Contains(CardTag.Wah))
            return;

        if (__result.Held is HashSet<CardTag> mutableSet)
        {
            mutableSet.Add(CardTag.Wah);
            return;
        }

        var held = new HashSet<CardTag>(__result.Held) { CardTag.Wah };
        __result = new MelodyCmd.MelodyWalk(held, __result.Resets, __result.ReachedPlay);
    }
}
