using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Cards.Common;
using SpearGuard.Code.Cards.Rare;
using SpearGuard.Code.Cards.Uncommon;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Keywords;
using SpearGuard.Code.Powers;
using SpearGuard.Code.Relics;

namespace SpearGuard.Code.Core;

/// <summary>
/// 全局战斗单体：驱动跨回合全局计数器与节奏判定、本回合出牌计数、
/// 打出一刻锁定手牌连携（LINKED）派发、寻回（RETRIEVE）上手、振枪自动打出以及对峙全局非目标惩罚。
/// </summary>
public sealed class SpearGuardModel() : CustomSingletonModel(HookType.Combat)
{
    public const int BasePlatingCap = 15;

    public sealed class ActivePlayFrame
    {
        public required CardModel Card { get; init; }
        public int CrossTurnCountBeforePlay { get; init; }
        public int AttacksPlayedBeforePlay { get; init; }
        public CardType? PreviousCardTypeBeforePlay { get; init; }
        public CardType? PreviousCardTypeInCombatBeforePlay { get; init; }
        public int OverworkInHandCountAtPlayStart { get; init; }
        public List<CardModel>? PendingLinkedTargets { get; set; }
        public bool IsFirstLinkedCardPlayedThisTurn { get; init; }
        public bool EndTurnAfterPlay { get; set; }
    }

    public sealed class CombatTracker
    {
        public int CrossTurnPlayCount;
        public int TurnPlayCount;
        public int AttacksPlayedThisTurn;
        public int LinkedTriggerCountThisTurn;
        public int LinkedCardsPlayedThisTurn;
        public int TotalLinkedCardsTriggeredInCombat;
        public bool LostHpSinceLastPlayerTurnStart;
        public int LastResetTurnNumber = -1;
        public CardType? LastCardTypeThisTurn;
        public CardType? LastCardTypeInCombat;
        public CardModel? LastCompletedCard;
        public CardType? LastCompletedCardPreviousTypeInCombat;
        public List<ActivePlayFrame> ActivePlayStack { get; } = [];
        public bool IsResolvingLinked;

        public void ResetForTurn(int turnNumber)
        {
            if (LastResetTurnNumber == turnNumber)
                return;

            LastResetTurnNumber = turnNumber;
            TurnPlayCount = 0;
            AttacksPlayedThisTurn = 0;
            LinkedTriggerCountThisTurn = 0;
            LinkedCardsPlayedThisTurn = 0;
            LastCardTypeThisTurn = null;
            LastCompletedCard = null;
            LastCompletedCardPreviousTypeInCombat = null;
            ActivePlayStack.Clear();
        }
    }

    private static readonly SpireField<PlayerCombatState, CombatTracker> Trackers = new(() => new CombatTracker());
    private static readonly SpireField<CardModel, int> GrantedLinkedDrawField = new(() => 0);
    private static readonly SpireField<CardModel, bool> SimplifiedField = new(() => false);

    public override bool ShouldReceiveCombatHooks => true;

    public static CombatTracker GetTracker(Player player)
    {
        if (player.PlayerCombatState is not { } state)
            return new CombatTracker();

        var tracker = Trackers[state] ??= new CombatTracker();
        if (tracker.LastResetTurnNumber != state.TurnNumber)
            tracker.ResetForTurn(state.TurnNumber);
        return tracker;
    }

    public static int GetCrossTurnPlayCount(Player player) =>
        GetTracker(player).CrossTurnPlayCount;

    public static int GetCrossTurnPlayCountBeforeCard(Player player, CardModel card)
    {
        var tracker = GetTracker(player);
        for (var i = tracker.ActivePlayStack.Count - 1; i >= 0; i--)
        {
            if (ReferenceEquals(tracker.ActivePlayStack[i].Card, card))
                return tracker.ActivePlayStack[i].CrossTurnCountBeforePlay;
        }

        return tracker.CrossTurnPlayCount;
    }

    public static int GetTurnPlayCount(Player player) =>
        GetTracker(player).TurnPlayCount;

    public static int GetLinkedTriggerCountThisTurn(Player player) =>
        GetTracker(player).LinkedTriggerCountThisTurn;

    public static int GetTotalLinkedCardsTriggeredInCombat(Player player) =>
        GetTracker(player).TotalLinkedCardsTriggeredInCombat;

    public static void ModifyCrossTurnPlayCount(Player player, int delta)
    {
        var tracker = GetTracker(player);
        tracker.CrossTurnPlayCount = Math.Max(0, tracker.CrossTurnPlayCount + delta);
        foreach (var relic in player.Relics.OfType<ICounterDisplayRelic>())
            relic.NotifyCounterChanged();
    }

    public static int GetGrantedLinkedDraw(CardModel card) =>
        GrantedLinkedDrawField[card];

    public static void GrantLinkedDraw(CardModel card, int drawAmount)
    {
        GrantedLinkedDrawField[card] = drawAmount;
        CardCmd.ApplyKeyword(card, SpearGuardKeywords.Linked);
    }

    public static bool IsSimplified(CardModel card) =>
        SimplifiedField[card];

    public static void SimplifyCard(CardModel card)
    {
        SimplifiedField[card] = true;
        CardCmd.ApplyKeyword(card, SpearGuardKeywords.Linked);
    }

    public static bool HasLostHpSinceLastTurnStart(Player player) =>
        GetTracker(player).LostHpSinceLastPlayerTurnStart;

    public static bool IsEnemyIntendingToAttack(Creature enemy) =>
        enemy.Monster?.NextMove?.Intents.Any(i => i.IntentType == IntentType.Attack || i is AttackIntent) == true;

    public static int GetPlatingCap(Creature creature) =>
        BasePlatingCap + creature.GetPowerAmount<PreserveArmorPower>();

    public static int GetNextPlayNumber(Player player) =>
        GetTracker(player).CrossTurnPlayCount + 1;

    public static bool IsCounterAtMost(Player player, int max) =>
        GetCrossTurnPlayCount(player) <= max;

    public static bool IsCounterAtLeast(Player player, int min) =>
        GetCrossTurnPlayCount(player) >= min;

    public static bool IsCounterMultipleOf(Player player, int divisor)
    {
        if (divisor <= 0)
            return false;

        var count = GetCrossTurnPlayCount(player);
        return count > 0 && count % divisor == 0;
    }

    public static bool IsCounterBeforeCardMultipleOf(Player player, CardModel card, int divisor)
    {
        if (divisor <= 0)
            return false;

        var count = GetCrossTurnPlayCountBeforeCard(player, card);
        return count > 0 && count % divisor == 0;
    }

    public static CardType? GetPreviousCardTypeInCombatBeforeCard(Player player, CardModel card)
    {
        var tracker = GetTracker(player);
        for (var i = tracker.ActivePlayStack.Count - 1; i >= 0; i--)
        {
            if (ReferenceEquals(tracker.ActivePlayStack[i].Card, card))
                return tracker.ActivePlayStack[i].PreviousCardTypeInCombatBeforePlay;
        }

        if (ReferenceEquals(tracker.LastCompletedCard, card))
            return tracker.LastCompletedCardPreviousTypeInCombat;

        return tracker.LastCardTypeInCombat;
    }

    public static bool WasPreviousCardType(Player player, CardType expectedType)
    {
        var tracker = GetTracker(player);
        if (tracker.ActivePlayStack.Count > 0)
            return tracker.ActivePlayStack[^1].PreviousCardTypeBeforePlay == expectedType;

        return tracker.LastCardTypeThisTurn == expectedType;
    }

    public static bool WasPreviousCardTypeThisTurn(Player player, CardModel card, CardType expectedType)
    {
        var tracker = GetTracker(player);
        for (var i = tracker.ActivePlayStack.Count - 1; i >= 0; i--)
        {
            if (ReferenceEquals(tracker.ActivePlayStack[i].Card, card))
                return tracker.ActivePlayStack[i].PreviousCardTypeBeforePlay == expectedType;
        }

        return tracker.LastCardTypeThisTurn == expectedType;
    }

    public static bool IsFirstAttackThisTurn(Player player, CardModel card)
    {
        var tracker = GetTracker(player);
        for (var i = tracker.ActivePlayStack.Count - 1; i >= 0; i--)
        {
            if (ReferenceEquals(tracker.ActivePlayStack[i].Card, card))
                return tracker.ActivePlayStack[i].AttacksPlayedBeforePlay == 0;
        }

        return tracker.AttacksPlayedThisTurn == 0;
    }

    public static void ScheduleEndTurnAfterPlay(Player player)
    {
        var tracker = GetTracker(player);
        if (tracker.ActivePlayStack.Count > 0)
            tracker.ActivePlayStack[^1].EndTurnAfterPlay = true;
    }

    public override Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != CombatSide.Player)
            return Task.CompletedTask;

        foreach (var player in combatState.Players)
        {
            if (!participants.Contains(player.Creature))
                continue;

            if (player.PlayerCombatState is { } state)
            {
                var tracker = Trackers[state] ??= new CombatTracker();
                tracker.ResetForTurn(state.TurnNumber);
            }
        }

        SharedKeywordRuntime.OnBeforeSideTurnStart(SpearGuardMainFile.ModId, side, participants, combatState);
        return Task.CompletedTask;
    }

    public override bool ShouldPlay(CardModel card, AutoPlayType autoPlayType) =>
        SharedKeywordRuntime.ShouldPlay(SpearGuardMainFile.ModId, card, autoPlayType, SpearGuardKeywords.Cautious);

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        SharedKeywordRuntime.OnBeforeCardPlayed(SpearGuardMainFile.ModId, cardPlay, SpearGuardKeywords.Cautious);

        if (!cardPlay.IsFirstInSeries || cardPlay.Card.Owner is not { } owner)
            return Task.CompletedTask;

        var tracker = GetTracker(owner);
        List<CardModel>? locked = null;
        var isFirstLinked = false;

        if (cardPlay.Card.Keywords.Contains(SpearGuardKeywords.Linked) && !tracker.IsResolvingLinked)
        {
            tracker.LinkedCardsPlayedThisTurn++;
            isFirstLinked = tracker.LinkedCardsPlayedThisTurn == 1;
            var hand = owner.GetHand();
            locked = hand
                .Where(c => !ReferenceEquals(c, cardPlay.Card) && c.Keywords.Contains(SpearGuardKeywords.Linked))
                .Select((card, index) => (card, index, priority: (card as ILinkedCard)?.LinkedPriority ?? 0))
                .OrderByDescending(x => x.priority)
                .ThenBy(x => x.index)
                .Select(x => x.card)
                .ToList();
        }

        var overworkInHand = cardPlay.Card.Type == CardType.Attack
            ? owner.GetHand().OfType<Overwork>().Count()
            : 0;

        tracker.ActivePlayStack.Add(new ActivePlayFrame
        {
            Card = cardPlay.Card,
            CrossTurnCountBeforePlay = tracker.CrossTurnPlayCount,
            AttacksPlayedBeforePlay = tracker.AttacksPlayedThisTurn,
            PreviousCardTypeBeforePlay = tracker.LastCardTypeThisTurn,
            PreviousCardTypeInCombatBeforePlay = tracker.LastCardTypeInCombat,
            OverworkInHandCountAtPlayStart = overworkInHand,
            PendingLinkedTargets = locked,
            IsFirstLinkedCardPlayedThisTurn = isFirstLinked
        });

        tracker.CrossTurnPlayCount++;
        tracker.TurnPlayCount++;
        if (cardPlay.Card.Type == CardType.Attack)
            tracker.AttacksPlayedThisTurn++;

        foreach (var relic in owner.Relics.OfType<ICounterDisplayRelic>())
            relic.NotifyCounterChanged();

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!cardPlay.IsLastInSeries || cardPlay.Card.Owner is not { } owner)
            return;

        var tracker = GetTracker(owner);

        ActivePlayFrame? frame = null;
        for (var i = tracker.ActivePlayStack.Count - 1; i >= 0; i--)
        {
            if (ReferenceEquals(tracker.ActivePlayStack[i].Card, cardPlay.Card))
            {
                frame = tracker.ActivePlayStack[i];
                tracker.ActivePlayStack.RemoveAt(i);
                break;
            }
        }

        tracker.LastCompletedCard = cardPlay.Card;
        tracker.LastCompletedCardPreviousTypeInCombat = frame?.PreviousCardTypeInCombatBeforePlay ?? tracker.LastCardTypeInCombat;
        tracker.LastCardTypeThisTurn = cardPlay.Card.Type;
        tracker.LastCardTypeInCombat = cardPlay.Card.Type;

        if (frame?.OverworkInHandCountAtPlayStart > 0
            && !CombatManager.Instance.IsOverOrEnding
            && owner.Creature.CombatState is { } combatState)
        {
            for (var i = 0; i < frame.OverworkInHandCountAtPlayStart; i++)
            {
                if (CombatManager.Instance.IsOverOrEnding)
                    break;

                var dazed = combatState.CreateCard<Dazed>(owner);
                await CardPileCmd.AddGeneratedCardToCombat(dazed, PileType.Discard, owner);
            }
        }

        if (frame?.PendingLinkedTargets is { } lockedTargets)
        {
            frame.PendingLinkedTargets = null;
            await SpearGuardCmd.ResolveLockedLinkedCards(
                choiceContext,
                owner,
                cardPlay.Card,
                lockedTargets,
                frame.IsFirstLinkedCardPlayedThisTurn);
        }

        if (frame?.EndTurnAfterPlay == true)
        {
            frame.EndTurnAfterPlay = false;
            if (!CombatManager.Instance.IsOverOrEnding)
                PlayerCmd.EndTurn(owner, false);
        }
    }

    public override async Task BeforeFlush(PlayerChoiceContext choiceContext, Player player)
    {
        if (CombatManager.Instance.IsOverOrEnding || player.Creature.IsDead || GetTurnPlayCount(player) > 4)
            return;

        var spears = player.GetHand().OfType<ResonantSpear>().ToList();
        if (spears.Count == 0)
            return;

        foreach (var spear in spears)
        {
            if (CombatManager.Instance.IsOverOrEnding)
                break;

            if (spear.Pile?.Type != PileType.Hand)
                continue;

            var standoffEnemies = player.GetStandoffOpponents();
            if (standoffEnemies.Count == 0)
                break;

            var target = player.RunState.Rng.CombatTargets.NextItem(standoffEnemies);
            await CardCmd.AutoPlay(choiceContext, spear, target);
        }
    }

    public override async Task AfterShuffle(PlayerChoiceContext choiceContext, Player shuffler) =>
        await SharedKeywordRuntime.OnAfterShuffle(SpearGuardMainFile.ModId, choiceContext, shuffler, SpearGuardKeywords.Retrieve);

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (dealer?.Player is { } dealerPlayer && props.IsPoweredAttack())
        {
            var overworkCount = dealerPlayer.GetHand().OfType<Overwork>().Count();
            if (overworkCount > 0)
                return 1m + 0.5m * overworkCount;
        }

        if (target == null
            || target.Player?.Character is not Character.SpearGuard
            || !props.IsPoweredAttack()
            || dealer == null
            || !dealer.IsEnemy)
            return 1m;

        if (dealer.HasPower<StandoffPower>())
            return 1m;

        var combatState = target.CombatState;
        if (combatState == null)
            return 1m;

        var hasActiveStandoffEnemy = combatState.HittableEnemies.Any(e => e.IsAlive && e.HasPower<StandoffPower>());
        if (!hasActiveStandoffEnemy)
            return 1m;

        return target.HasPower<CounterReconPower>()
            ? CounterReconPower.ReducedStandoffPenaltyMultiplier
            : StandoffPower.DamageMultiplier;
    }

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (power is not StandoffPower
            || amount <= 0m
            || applier?.Player is not { } player
            || power.Owner is not { IsEnemy: true }
            || !player.Creature.IsAlive
            || CombatManager.Instance.IsOverOrEnding)
            return;

        var handHatreds = player.GetHand().OfType<Hatred>().ToList();
        var drawHatreds = player.GetDrawPile().OfType<Hatred>().ToList();
        var discardHatreds = player.GetDiscardPile().OfType<Hatred>().ToList();

        foreach (var h in handHatreds)
            h.IncreaseDamageFromStandoff();
        foreach (var h in drawHatreds)
            h.IncreaseDamageFromStandoff();
        foreach (var h in discardHatreds)
            h.IncreaseDamageFromStandoff();

        if (discardHatreds.Count == 0)
            return;

        var handPile = CardPile.Get(PileType.Hand, player);
        if (handPile == null)
            return;

        var availableSpace = Math.Max(0, CardPile.MaxCardsInHand - handPile.Cards.Count);
        foreach (var h in discardHatreds.Take(availableSpace))
        {
            if (h.Pile?.Type == PileType.Discard)
                await CardPileCmd.Add(h, PileType.Hand);
        }
    }

    public override Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (target.IsPlayer && target.Player is { } p && result.UnblockedDamage > 0)
            GetTracker(p).LostHpSinceLastPlayerTurnStart = true;

        return Task.CompletedTask;
    }

    public override Task AfterCurrentHpChanged(Creature creature, decimal delta)
    {
        if (creature.IsPlayer && creature.Player is { } p && delta < 0m)
            GetTracker(p).LostHpSinceLastPlayerTurnStart = true;

        return Task.CompletedTask;
    }

    public override Task AfterSideTurnStartLate(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != CombatSide.Player)
            return Task.CompletedTask;

        foreach (var player in combatState.Players)
        {
            if (participants.Contains(player.Creature))
                GetTracker(player).LostHpSinceLastPlayerTurnStart = false;
        }

        return Task.CompletedTask;
    }

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        if (card is Ambush
            && card.Owner is { } owner
            && IsCounterMultipleOf(owner, Ambush.CounterDivisor))
        {
            modifiedCost = Math.Max(0m, originalCost - Ambush.CostReduction);
            return true;
        }

        if (card is IronWall && card.Owner is { } ironWallOwner)
        {
            var standoffCount = ironWallOwner.GetStandoffOpponents().Count;
            if (standoffCount > 0)
            {
                modifiedCost = Math.Max(0m, originalCost - standoffCount);
                return true;
            }
        }

        modifiedCost = originalCost;
        return false;
    }

    public override bool TryModifyPowerAmountReceived(
        PowerModel canonicalPower,
        Creature target,
        decimal amount,
        Creature? applier,
        out decimal modifiedAmount)
    {
        modifiedAmount = amount;
        if (canonicalPower is not PlatingPower || amount <= 0m)
            return false;

        var isSpearGuard = target.Player?.Character is Character.SpearGuard;
        if (!isSpearGuard && !target.HasPower<PreserveArmorPower>())
            return false;

        var cap = GetPlatingCap(target);
        var current = target.GetPowerAmount<PlatingPower>();
        var remaining = Math.Max(0, cap - current);
        if (amount <= remaining)
            return false;

        modifiedAmount = remaining;
        return true;
    }
}
