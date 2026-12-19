using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Cards.Common;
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
    public sealed class CombatTracker
    {
        public int CrossTurnPlayCount;
        public int TurnPlayCount;
        public int LastResetTurnNumber = -1;
        public CardType? LastCardTypeThisTurn;
        public CardType? PreviousCardTypeBeforeCurrent;
        public CardModel? CurrentPlayingCard;
        public int CrossTurnCountBeforeCurrentPlay;
        public CardModel? PendingLinkedSource;
        public List<CardModel>? PendingLinkedTargets;
        public bool IsResolvingLinked;

        public void ResetForTurn(int turnNumber)
        {
            if (LastResetTurnNumber == turnNumber)
                return;

            LastResetTurnNumber = turnNumber;
            TurnPlayCount = 0;
            LastCardTypeThisTurn = null;
            PreviousCardTypeBeforeCurrent = null;
            CurrentPlayingCard = null;
            PendingLinkedSource = null;
            PendingLinkedTargets = null;
        }
    }

    private static readonly SpireField<PlayerCombatState, CombatTracker> Trackers = new(() => new CombatTracker());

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
        return ReferenceEquals(tracker.CurrentPlayingCard, card)
            ? tracker.CrossTurnCountBeforeCurrentPlay
            : tracker.CrossTurnPlayCount;
    }

    public static int GetTurnPlayCount(Player player) =>
        GetTracker(player).TurnPlayCount;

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

    public static bool WasPreviousCardType(Player player, CardType expectedType) =>
        GetTracker(player).PreviousCardTypeBeforeCurrent == expectedType;

    public static bool WasPreviousCardTypeThisTurn(Player player, CardModel card, CardType expectedType)
    {
        var tracker = GetTracker(player);
        return ReferenceEquals(tracker.CurrentPlayingCard, card)
            ? tracker.PreviousCardTypeBeforeCurrent == expectedType
            : tracker.LastCardTypeThisTurn == expectedType;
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

        return Task.CompletedTask;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (!cardPlay.IsFirstInSeries || cardPlay.Card.Owner is not { } owner)
            return Task.CompletedTask;

        var tracker = GetTracker(owner);
        tracker.CrossTurnCountBeforeCurrentPlay = tracker.CrossTurnPlayCount;
        tracker.CurrentPlayingCard = cardPlay.Card;
        tracker.PreviousCardTypeBeforeCurrent = tracker.LastCardTypeThisTurn;

        if (cardPlay.Card.Keywords.Contains(SpearGuardKeywords.Linked) && !tracker.IsResolvingLinked)
        {
            var hand = owner.GetHand();
            var locked = hand
                .Where(c => !ReferenceEquals(c, cardPlay.Card) && c.Keywords.Contains(SpearGuardKeywords.Linked))
                .Select((card, index) => (card, index, priority: (card as ILinkedCard)?.LinkedPriority ?? 0))
                .OrderByDescending(x => x.priority)
                .ThenBy(x => x.index)
                .Select(x => x.card)
                .ToList();

            tracker.PendingLinkedSource = cardPlay.Card;
            tracker.PendingLinkedTargets = locked;
        }

        tracker.CrossTurnPlayCount++;
        tracker.TurnPlayCount++;

        foreach (var relic in owner.Relics.OfType<TarnishedMedal>())
            relic.NotifyCounterChanged();

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!cardPlay.IsLastInSeries || cardPlay.Card.Owner is not { } owner)
            return;

        var tracker = GetTracker(owner);
        tracker.LastCardTypeThisTurn = cardPlay.Card.Type;
        if (ReferenceEquals(tracker.CurrentPlayingCard, cardPlay.Card))
            tracker.CurrentPlayingCard = null;

        if (ReferenceEquals(tracker.PendingLinkedSource, cardPlay.Card))
        {
            var lockedTargets = tracker.PendingLinkedTargets ?? [];
            tracker.PendingLinkedSource = null;
            tracker.PendingLinkedTargets = null;

            await SpearGuardCmd.ResolveLockedLinkedCards(choiceContext, owner, cardPlay.Card, lockedTargets);
        }
    }

    public override async Task BeforeFlush(PlayerChoiceContext choiceContext, Player player)
    {
        if (CombatManager.Instance.IsOverOrEnding || GetTurnPlayCount(player) > 4)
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

    public override async Task AfterShuffle(PlayerChoiceContext choiceContext, Player shuffler)
    {
        var drawPile = PileType.Draw.GetPile(shuffler);
        var handPile = PileType.Hand.GetPile(shuffler);

        var retrieveCards = drawPile.Cards
            .Where(c => c.Keywords.Contains(SpearGuardKeywords.Retrieve))
            .ToList();

        if (retrieveCards.Count == 0)
            return;

        var availableSpace = Math.Max(0, CardPile.MaxCardsInHand - handPile.Cards.Count);
        if (availableSpace <= 0)
            return;

        var toMove = retrieveCards.Take(availableSpace).ToList();
        await CardPileCmd.Add(toMove, PileType.Hand);
    }

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (target == null || !target.IsPlayer || !props.IsPoweredAttack() || dealer == null || !dealer.IsEnemy)
            return 1m;

        if (dealer.HasPower<StandoffPower>())
            return 1m;

        var combatState = target.CombatState;
        if (combatState == null)
            return 1m;

        var hasActiveStandoffEnemy = combatState.HittableEnemies.Any(e => e.IsAlive && e.HasPower<StandoffPower>());
        return hasActiveStandoffEnemy ? StandoffPower.DamageMultiplier : 1m;
    }
}
