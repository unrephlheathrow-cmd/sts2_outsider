using HarmonyLib;
using LoneSwordKnight.Code.Cards.Rare;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Powers;
using LoneSwordKnight.Code.Relics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Patches;

[HarmonyPatch]
public static class RareMechanicsPatch
{
    /// <summary>
    /// 杀手锏 (TrumpCard): 易伤与摧残的效果在此牌上翻倍。
    /// - 仅易伤: +50% -> +100% (2.0x)
    /// - 易伤+摧残: 易伤翻倍(+100%) 且 摧残的翻倍效果翻倍(+200%额外) -> +300% (4.0x)
    /// </summary>
    [HarmonyPatch(typeof(VulnerablePower), nameof(VulnerablePower.ModifyDamageMultiplicative))]
    [HarmonyPostfix]
    public static void TrumpCardVulnerablePostfix(
        VulnerablePower __instance,
        Creature? target,
        ValueProp props,
        CardModel? cardSource,
        ref decimal __result)
    {
        if (cardSource is not TrumpCard || !props.IsPoweredAttack() || target != __instance.Owner || __result <= 1m)
            return;

        var bonus = __result - 1m;
        if (target.HasPower<DebilitatePower>())
        {
            // Vanilla already doubled the Vulnerable bonus once for Debilitate (bonus = 2 * baseVuln).
            // Doubling Vulnerable (2x) and doubling Debilitate's +100% bonus (+200% -> 3x of doubled Vuln) yields 6 * baseVuln = 3 * bonus.
            __result = 1m + bonus * 3m;
        }
        else
        {
            __result = 1m + bonus * 2m;
        }
    }

    /// <summary>
    /// 举剑 (AllEnemyNextAttackPower): 将下一张单目标/随机目标攻击牌的攻击指令转为对所有敌人生效。
    /// </summary>
    [HarmonyPatch(typeof(AttackCommand), nameof(AttackCommand.Execute))]
    [HarmonyPrefix]
    public static void AllEnemyNextAttackExecutePrefix(AttackCommand __instance)
    {
        if (LoneSwordCmd.IsAllEnemyExpansionSuppressed)
            return;

        if (__instance.IsMultiTargeted && !__instance.IsRandomlyTargeted)
            return;

        if (__instance.ModelSource is not CardModel card || card.Type != CardType.Attack)
            return;

        var ownerCreature = card.Owner?.Creature;
        if (ownerCreature == null || card.CombatState == null)
            return;

        var power = ownerCreature.GetPower<AllEnemyNextAttackPower>();
        if (power == null || !ReferenceEquals(power.ActiveAttackCard, card))
            return;

        __instance.SingleTarget = null;
        __instance._combatState = null;
        __instance.IsRandomlyTargeted = false;
        __instance.TargetingAllOpponents(card.CombatState);
    }

    /// <summary>
    /// 狮子纹章 (LionCrest) -> 世袭徽记 (HereditaryInsignia) 在 Touch of Orobas 中的注册。
    /// </summary>
    [HarmonyPatch(typeof(TouchOfOrobas), nameof(TouchOfOrobas.RefinementUpgrades), MethodType.Getter)]
    [HarmonyPostfix]
    public static void TouchOfOrobasRefinementUpgradesPostfix(Dictionary<ModelId, RelicModel> __result)
    {
        __result[ModelDb.Relic<LionCrest>().Id] = ModelDb.Relic<HereditaryInsignia>();
    }

    private static bool ShouldPreserveEnemyDebuff(PowerModel? power)
    {
        if (power is not (VulnerablePower or WeakPower or PoisonPower or MarkPower))
            return false;

        if (power.Amount <= 0 || power.Owner is not { IsEnemy: true, IsAlive: true } owner || CombatManager.Instance.IsOverOrEnding)
            return false;

        if (owner.CombatState?.Players is not { } players)
            return false;

        foreach (var player in players)
        {
            if (player.Creature.GetPower<GrandmasterFormPower>() is { } form)
            {
                form.Flash();
                return true;
            }
        }

        return false;
    }

    [HarmonyPatch(typeof(PowerCmd), nameof(PowerCmd.Decrement))]
    [HarmonyPrefix]
    public static bool PinnacleFormDecrementPrefix(PowerModel power, ref Task __result)
    {
        if (!ShouldPreserveEnemyDebuff(power))
            return true;

        __result = Task.CompletedTask;
        return false;
    }

    [HarmonyPatch(typeof(PowerCmd), nameof(PowerCmd.TickDownDuration))]
    [HarmonyPrefix]
    public static bool PinnacleFormTickDownDurationPrefix(PowerModel power, ref Task __result)
    {
        if (!ShouldPreserveEnemyDebuff(power))
            return true;

        __result = Task.CompletedTask;
        return false;
    }

    [HarmonyPatch(typeof(PowerCmd), nameof(PowerCmd.ModifyAmount))]
    [HarmonyPrefix]
    public static bool PinnacleFormModifyAmountPrefix(PowerModel power, decimal offset, ref Task<int> __result)
    {
        if (offset >= 0m || !ShouldPreserveEnemyDebuff(power))
            return true;

        __result = Task.FromResult(power.Amount);
        return false;
    }

    [HarmonyPatch(typeof(PowerCmd), nameof(PowerCmd.Remove), [typeof(PowerModel)])]
    [HarmonyPrefix]
    public static bool PinnacleFormRemovePrefix(PowerModel power, ref Task __result)
    {
        if (!ShouldPreserveEnemyDebuff(power))
            return true;

        __result = Task.CompletedTask;
        return false;
    }
}
