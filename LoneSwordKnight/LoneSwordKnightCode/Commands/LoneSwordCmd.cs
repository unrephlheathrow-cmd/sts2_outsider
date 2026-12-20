using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Commands;

public static class LoneSwordCmd
{
    private static readonly AsyncLocal<int> SuppressAllEnemyExpansionDepth = new();

    private static int _markApplyBatchSeq;

    private static readonly AsyncLocal<int> CurrentMarkApplyBatchIdLocal = new();

    public static int CurrentMarkApplyBatchId => CurrentMarkApplyBatchIdLocal.Value;

    public static bool IsAllEnemyExpansionSuppressed => SuppressAllEnemyExpansionDepth.Value > 0;

    public static IDisposable SuppressAllEnemyExpansion()
    {
        var prev = SuppressAllEnemyExpansionDepth.Value;
        SuppressAllEnemyExpansionDepth.Value = prev + 1;
        return new SuppressionScope(prev);
    }

    private sealed class SuppressionScope(int previousDepth) : IDisposable
    {
        private bool _disposed;
        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            SuppressAllEnemyExpansionDepth.Value = previousDepth;
        }
    }

    public static bool IsExpandedToAllEnemies(Creature applier, CardModel? source) =>
        ShouldExpandAttackCardToAllEnemies(applier, source);

    public static IReadOnlyList<Creature> ResolveAttackTargets(Player owner, Creature? primaryTarget, CardModel source)
    {
        if (ShouldExpandAttackCardToAllEnemies(owner.Creature, source))
            return owner.GetAllOpponents();

        return primaryTarget != null && primaryTarget.IsAlive ? [primaryTarget] : [];
    }

    public static async Task EnterStance(
        PlayerChoiceContext ctx,
        Player player,
        StanceType newStance,
        CardModel? sourceCard = null,
        int sourcePlayIndex = -1,
        bool preserveBoostIfAlreadyInStance = false)
    {
        if (newStance == StanceType.None)
        {
            await ExitStance(ctx, player, sourceCard);
            return;
        }

        var creature = player.Creature;
        var oldStance = creature.GetCurrentStance();

        if (oldStance == newStance)
        {
            // Keep entry guard updated so the card re-entering/refreshing the same stance does not exit it,
            // while optionally preserving active 2x boost for the remainder of the current play (e.g. UnstoppablePower).
            if (GetStancePower(creature, newStance) is { } existing)
                existing.MarkEnteredBy(sourceCard, sourcePlayIndex, skipBoost: !preserveBoostIfAlreadyInStance);
            return;
        }

        await RemoveActiveStancePowerInternal(creature);

        StancePowerBase? applied = newStance switch
        {
            StanceType.Forehand => await PowerCmd.Apply<ForehandStancePower>(ctx, creature, 1m, creature, sourceCard),
            StanceType.Backhand => await PowerCmd.Apply<BackhandStancePower>(ctx, creature, 1m, creature, sourceCard),
            StanceType.TwoHanded => await PowerCmd.Apply<TwoHandedStancePower>(ctx, creature, 1m, creature, sourceCard),
            _ => null
        };

        applied?.MarkEnteredBy(sourceCard, sourcePlayIndex, skipBoost: true);

        await LoneSwordHook.OnStanceChanged(ctx, player, oldStance, newStance, sourceCard);
    }

    public static async Task ExitStance(
        PlayerChoiceContext ctx,
        Player player,
        CardModel? sourceCard = null)
    {
        var creature = player.Creature;
        var oldStance = creature.GetCurrentStance();
        if (oldStance == StanceType.None)
            return;

        await RemoveActiveStancePowerInternal(creature);
        await LoneSwordHook.OnStanceChanged(ctx, player, oldStance, StanceType.None, sourceCard);
    }

    public static async Task ApplyMark(
        PlayerChoiceContext ctx,
        Creature target,
        int amount,
        Creature applier,
        CardModel? source)
    {
        if (amount <= 0)
            return;

        // If Raise Blade (AllEnemyNextAttackPower) is active for this Attack card, expand single-target Mark to all opponents.
        if (ShouldExpandAttackCardToAllEnemies(applier, source) && applier.Player is { } player)
        {
            await ApplyMark(ctx, player.GetAllOpponents(), amount, applier, source);
            return;
        }

        if (!target.IsAlive)
            return;

        var before = target.GetMarkAmount();
        var totalAmount = ApplyDeadStareBonus(applier, amount);
        await PowerCmd.Apply<MarkPower>(ctx, target, totalAmount, applier, source);

        var appliedDelta = target.GetMarkAmount() - before;
        if (appliedDelta > 0 && applier.Player is { } applierPlayer)
        {
            var batchId = Interlocked.Increment(ref _markApplyBatchSeq);
            var previousBatchId = CurrentMarkApplyBatchIdLocal.Value;
            try
            {
                CurrentMarkApplyBatchIdLocal.Value = batchId;
                await LoneSwordHook.OnMarkApplied(ctx, applierPlayer, target, appliedDelta, source);
            }
            finally
            {
                CurrentMarkApplyBatchIdLocal.Value = previousBatchId;
            }
        }
    }

    public static async Task ApplyMark(
        PlayerChoiceContext ctx,
        IEnumerable<Creature> targets,
        int amount,
        Creature applier,
        CardModel? source)
    {
        if (amount <= 0)
            return;

        var alive = targets.Where(t => t.IsAlive).ToList();
        if (alive.Count == 0)
            return;

        var beforeAmounts = alive.ToDictionary(e => e, e => e.GetMarkAmount());
        var totalAmount = ApplyDeadStareBonus(applier, amount);
        await PowerCmd.Apply<MarkPower>(ctx, alive, totalAmount, applier, source);

        if (applier.Player is { } applierPlayer)
        {
            var batchId = Interlocked.Increment(ref _markApplyBatchSeq);
            var previousBatchId = CurrentMarkApplyBatchIdLocal.Value;
            try
            {
                foreach (var enemy in alive)
                {
                    var delta = enemy.GetMarkAmount() - beforeAmounts[enemy];
                    if (delta > 0)
                    {
                        CurrentMarkApplyBatchIdLocal.Value = batchId;
                        await LoneSwordHook.OnMarkApplied(ctx, applierPlayer, enemy, delta, source);
                    }
                }
            }
            finally
            {
                CurrentMarkApplyBatchIdLocal.Value = previousBatchId;
            }
        }
    }

    private static int ApplyDeadStareBonus(Creature applier, int baseAmount)
    {
        var deadStare = applier.GetPower<DeadStarePower>();
        if (deadStare == null || deadStare.Amount <= 0)
            return baseAmount;

        deadStare.Flash();
        return baseAmount + deadStare.Amount;
    }

    public static async Task TriggerMark(
        PlayerChoiceContext ctx,
        Player player,
        Creature? target,
        int times = 1,
        CardModel? source = null,
        bool allowAllEnemyExpansion = true)
    {
        if (times <= 0)
            return;

        if (allowAllEnemyExpansion && ShouldExpandAttackCardToAllEnemies(player.Creature, source))
        {
            await TriggerMarkAll(ctx, player, times, source);
            return;
        }

        if (target == null || !target.IsAlive)
            return;

        var mark = target.GetPower<MarkPower>();
        if (mark == null || mark.Amount <= 0)
            return;

        var baseDamage = mark.Amount;
        var effectiveDamage = ComputeMarkTriggerDamage(player.Creature, target, baseDamage, source);
        mark.Flash();

        for (var i = 0; i < times; i++)
        {
            if (!target.IsAlive)
                break;

            await CreatureCmd.Damage(ctx, target, effectiveDamage, ValueProp.Unpowered, player.Creature, source, null);
            await LoneSwordHook.OnMarkTriggered(ctx, player, target, effectiveDamage, source);
        }

        if (target.IsAlive && target.GetPower<MarkPower>() is { } remainingMark)
        {
            var pinnacle = player.Creature.GetPower<GrandmasterFormPower>();
            if (pinnacle != null)
            {
                pinnacle.Flash();
            }
            else
            {
                await PowerCmd.Remove(remainingMark);
            }
        }
    }

    public static async Task TriggerMarkAll(
        PlayerChoiceContext ctx,
        Player player,
        int times = 1,
        CardModel? source = null)
    {
        if (times <= 0)
            return;

        var opponents = player.GetAllOpponents();
        foreach (var enemy in opponents)
        {
            await TriggerMark(ctx, player, enemy, times, source, allowAllEnemyExpansion: false);
        }
    }

    private static int ComputeMarkTriggerDamage(Creature dealer, Creature target, int baseDamage, CardModel? source)
    {
        var resonant = dealer.GetPower<ResonantBladePower>();
        if (resonant == null)
            return baseDamage;

        var vuln = target.GetPower<VulnerablePower>();
        if (vuln == null)
            return baseDamage;

        var mult = vuln.ModifyDamageMultiplicative(target, baseDamage, ValueProp.Move, dealer, source, null);
        if (mult <= 1m)
            return baseDamage;

        resonant.Flash();
        return (int)Math.Floor(baseDamage * mult);
    }

    private static bool ShouldExpandAttackCardToAllEnemies(Creature applier, CardModel? source)
    {
        if (source == null || source.Type != MegaCrit.Sts2.Core.Entities.Cards.CardType.Attack)
            return false;

        var power = applier.GetPower<AllEnemyNextAttackPower>();
        return power != null && ReferenceEquals(power.ActiveAttackCard, source);
    }

    private static StancePowerBase? GetStancePower(Creature creature, StanceType stance) => stance switch
    {
        StanceType.Forehand => creature.GetPower<ForehandStancePower>(),
        StanceType.Backhand => creature.GetPower<BackhandStancePower>(),
        StanceType.TwoHanded => creature.GetPower<TwoHandedStancePower>(),
        _ => null
    };

    private static async Task RemoveActiveStancePowerInternal(Creature creature)
    {
        if (creature.GetPower<ForehandStancePower>() is { } f)
            await PowerCmd.Remove(f);
        if (creature.GetPower<BackhandStancePower>() is { } b)
            await PowerCmd.Remove(b);
        if (creature.GetPower<TwoHandedStancePower>() is { } t)
            await PowerCmd.Remove(t);
    }
}
