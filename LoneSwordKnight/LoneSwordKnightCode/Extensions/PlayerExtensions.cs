using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Extensions;

public static class PlayerExtensions
{
    public static IReadOnlyList<CardModel> GetHand(this Player player) =>
        PileType.Hand.GetPile(player).Cards;

    public static IReadOnlyList<CardModel> GetDiscardPile(this Player player) =>
        PileType.Discard.GetPile(player).Cards;

    public static IReadOnlyList<CardModel> GetDrawPile(this Player player) =>
        PileType.Draw.GetPile(player).Cards;

    public static IReadOnlyList<CardModel> GetExhaustPile(this Player player) =>
        PileType.Exhaust.GetPile(player).Cards;

    public static IReadOnlyList<Creature> GetAllOpponents(this Player player) =>
        player.Creature.CombatState?
            .GetOpponentsOf(player.Creature)
            .Where(c => c.IsHittable)
            .ToArray()
        ?? [];

    public static bool IntendsToAttack(this Creature? creature) =>
        creature?.Monster?.IntendsToAttack == true;

    public static int GetIntentTotalAttackDamage(this Creature creature, Player player)
    {
        var intents = creature.Monster?.NextMove?.Intents;
        if (intents == null || creature.CombatState is not { } combatState)
            return 0;

        var total = 0;
        foreach (var intent in intents)
        {
            if (intent is AttackIntent attackIntent && attackIntent.DamageCalc is { } damageCalc)
            {
                var singleDamage = Hook.ModifyDamage(
                    player.RunState,
                    combatState,
                    player.Creature,
                    creature,
                    damageCalc(),
                    ValueProp.Move,
                    null,
                    null,
                    ModifyDamageHookType.All,
                    CardPreviewMode.None,
                    out _);
                var perHit = Math.Max(0, (int)singleDamage);
                total += perHit * Math.Max(1, attackIntent.Repeats);
            }
        }

        return total;
    }

    public static bool HasSpecialKeyword(this CardModel card) =>
        card.Keywords.Count > 0;

    public static StanceType GetCurrentStance(this Creature creature)
    {
        if (creature.HasPower<ForehandStancePower>())
            return StanceType.Forehand;
        if (creature.HasPower<BackhandStancePower>())
            return StanceType.Backhand;
        if (creature.HasPower<TwoHandedStancePower>())
            return StanceType.TwoHanded;
        return StanceType.None;
    }

    public static int GetMarkAmount(this Creature? creature) =>
        creature?.GetPowerAmount<MarkPower>() ?? 0;
}
