using HarmonyLib;
using LoneSwordKnight.Code.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Patches;

public interface ICustomTargetFilterCard
{
    bool IsCustomValidTarget(Creature target);
}

[HarmonyPatch]
public static class TargetFilterPatch
{
    [HarmonyPatch(typeof(CardModel), nameof(CardModel.IsValidTarget))]
    [HarmonyPostfix]
    public static void IsValidTargetPostfix(CardModel __instance, Creature? target, ref bool __result)
    {
        if (!__result || target == null)
            return;

        if (__instance is ICustomTargetFilterCard filter)
            __result = filter.IsCustomValidTarget(target);
    }

    [HarmonyPatch(typeof(CardCmd), nameof(CardCmd.AutoPlay))]
    [HarmonyPrefix]
    public static bool AutoPlayTargetFilterPrefix(
        PlayerChoiceContext choiceContext,
        CardModel card,
        ref Creature? target,
        ref Task __result)
    {
        if (card is not ICustomTargetFilterCard filter || card.TargetType != TargetType.AnyEnemy)
            return true;

        if (CombatManager.Instance.IsOverOrEnding || card.Owner?.Creature.IsDead == true)
            return true;

        if (target != null && target.IsHittable && filter.IsCustomValidTarget(target))
            return true;

        if (card.Owner is not { } owner)
        {
            __result = Task.CompletedTask;
            return false;
        }

        var validTargets = owner.GetAllOpponents().Where(filter.IsCustomValidTarget).ToList();
        if (validTargets.Count == 0)
        {
            __result = CardCmd.MoveToResultPileWithoutPlaying(choiceContext, card);
            return false;
        }

        target = owner.RunState.Rng.CombatTargets.NextItem(validTargets);
        return true;
    }
}
