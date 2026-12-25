using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Core;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Patches;

/// <summary>
/// 久经考验：若玩家自上回合开始以来未损失生命值，跳过本回合开始的覆甲衰减。
/// </summary>
[HarmonyPatch(typeof(PlatingPower), nameof(PlatingPower.AfterSideTurnStart))]
public static class BattleTestedPlatingPatch
{
    [HarmonyPrefix]
    private static bool Prefix(
        PlatingPower __instance,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ref Task __result)
    {
        if (side == CombatSide.Player
            && __instance.Owner is { IsPlayer: true, Player: { } player } owner
            && participants.Contains(owner)
            && owner.HasPower<BattleTestedPower>()
            && !SpearGuardModel.HasLostHpSinceLastTurnStart(player))
        {
            owner.GetPower<BattleTestedPower>()?.Flash();
            __result = Task.CompletedTask;
            return false;
        }

        return true;
    }
}
