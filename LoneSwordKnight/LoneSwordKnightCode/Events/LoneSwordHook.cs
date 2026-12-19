using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Events;

public static class LoneSwordHook
{
    public static Task OnStanceChanged(
        PlayerChoiceContext ctx,
        Player player,
        StanceType oldStance,
        StanceType newStance,
        CardModel? source)
    {
        var cs = player.Creature.CombatState;
        if (cs == null)
            return Task.CompletedTask;

        return HookUtils.Dispatch<IOnStanceChanged>(cs, ctx,
            m => m.OnStanceChanged(ctx, player, oldStance, newStance, source));
    }

    public static Task OnMarkApplied(
        PlayerChoiceContext ctx,
        Player player,
        Creature target,
        int amount,
        CardModel? source)
    {
        var cs = player.Creature.CombatState;
        if (cs == null)
            return Task.CompletedTask;

        return HookUtils.Dispatch<IOnMarkApplied>(cs, ctx,
            m => m.OnMarkApplied(ctx, player, target, amount, source));
    }

    public static Task OnMarkTriggered(
        PlayerChoiceContext ctx,
        Player player,
        Creature target,
        int damageAmount,
        CardModel? source)
    {
        var cs = player.Creature.CombatState;
        if (cs == null)
            return Task.CompletedTask;

        return HookUtils.Dispatch<IOnMarkTriggered>(cs, ctx,
            m => m.OnMarkTriggered(ctx, player, target, damageAmount, source));
    }
}
