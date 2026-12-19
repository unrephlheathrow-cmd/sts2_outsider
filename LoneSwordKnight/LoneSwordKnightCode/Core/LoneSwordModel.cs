using BaseLib.Abstracts;
using BaseLib.Utils;
using LoneSwordKnight.Code.Cards.Rare;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Keywords;
using LoneSwordKnight.Code.Powers;
using LoneSwordKnight.Code.Relics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Core;

/// <summary>
/// Global combat singleton powering cross-character keywords Cautious (谨慎) and Retrieve (寻回),
/// per-turn trackers, and discard-pile listeners (such as ThousandWeightPoint / 千钧一点).
/// </summary>
public sealed class LoneSwordModel() : CustomSingletonModel(HookType.Combat), IOnMarkApplied
{
    public sealed class TurnTracker
    {
        public int LastResetTurnNumber = -1;
        public bool CautiousPlayedThisTurn;
        public bool CatchBreathTriggeredThisTurn;
        public bool MarkAppliedThisTurn;
        public CardModel? HighStanceBypassCard;

        public void ResetForTurn(int turnNumber)
        {
            LastResetTurnNumber = turnNumber;
            CautiousPlayedThisTurn = false;
            CatchBreathTriggeredThisTurn = false;
            MarkAppliedThisTurn = false;
            HighStanceBypassCard = null;
        }
    }

    private static readonly SpireField<PlayerCombatState, TurnTracker> Trackers = new(() => new TurnTracker());

    public override bool ShouldReceiveCombatHooks => true;

    public static TurnTracker GetTracker(Player player)
    {
        if (player.PlayerCombatState is not { } state)
            return new TurnTracker();

        var tracker = Trackers[state] ??= new TurnTracker();
        if (tracker.LastResetTurnNumber != state.TurnNumber)
            tracker.ResetForTurn(state.TurnNumber);
        return tracker;
    }

    public static void MarkHighStanceBypass(Player player, CardModel card)
    {
        GetTracker(player).HighStanceBypassCard = card;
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
                var tracker = Trackers[state] ??= new TurnTracker();
                tracker.ResetForTurn(state.TurnNumber);
            }
        }

        return Task.CompletedTask;
    }

    public override bool ShouldPlay(CardModel card, AutoPlayType autoPlayType)
    {
        // Passive plays (Stampede/惊逃, Simpleton/傻瓜, Cascade/倾泻, Sly/奇巧, etc.) are never restricted by Cautious.
        if (autoPlayType != AutoPlayType.None)
            return true;

        if (!card.Keywords.Contains(LoneSwordKeywords.Cautious))
            return true;

        if (card.Owner is not { } owner)
            return true;

        if (owner.Creature.HasPower<PhantomRapierPower>())
            return true;

        if (owner.Creature.HasPower<HighStancePower>())
            return true;

        if (owner.GetRelic<GoldSwordTassel>()?.IsReadyThisCombat == true)
            return true;

        return !GetTracker(owner).CautiousPlayedThisTurn;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.IsAutoPlay || !cardPlay.IsFirstInSeries)
            return Task.CompletedTask;

        if (cardPlay.Card.Owner is not { } owner)
            return Task.CompletedTask;

        if (!cardPlay.Card.Keywords.Contains(LoneSwordKeywords.Cautious))
            return Task.CompletedTask;

        var tracker = GetTracker(owner);
        if (ReferenceEquals(tracker.HighStanceBypassCard, cardPlay.Card))
            return Task.CompletedTask;

        if (owner.Creature.HasPower<PhantomRapierPower>())
            return Task.CompletedTask;

        if (owner.GetRelic<GoldSwordTassel>()?.TryConsumeForManualCautiousPlay() == true)
            return Task.CompletedTask;

        tracker.CautiousPlayedThisTurn = true;
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!cardPlay.IsLastInSeries || cardPlay.Card.Owner is not { } owner)
            return Task.CompletedTask;

        var tracker = GetTracker(owner);
        if (ReferenceEquals(tracker.HighStanceBypassCard, cardPlay.Card))
            tracker.HighStanceBypassCard = null;

        return Task.CompletedTask;
    }

    public override async Task AfterShuffle(PlayerChoiceContext choiceContext, Player shuffler)
    {
        var drawPile = PileType.Draw.GetPile(shuffler);
        var handPile = PileType.Hand.GetPile(shuffler);

        var retrieveCards = drawPile.Cards
            .Where(c => c.Keywords.Contains(LoneSwordKeywords.Retrieve))
            .ToList();

        if (retrieveCards.Count == 0)
            return;

        var availableSpace = Math.Max(0, CardPile.MaxCardsInHand - handPile.Cards.Count);
        if (availableSpace <= 0)
            return;

        var toMove = retrieveCards.Take(availableSpace).ToList();
        await CardPileCmd.Add(toMove, PileType.Hand);
    }

    public async Task OnMarkApplied(
        PlayerChoiceContext ctx,
        Player player,
        Creature target,
        int amount,
        CardModel? source)
    {
        var discardPile = PileType.Discard.GetPile(player);
        var handPile = PileType.Hand.GetPile(player);

        var returningCards = discardPile.Cards
            .Where(c => c is ThousandWeightPoint)
            .ToList();

        if (returningCards.Count == 0)
            return;

        var availableSpace = Math.Max(0, CardPile.MaxCardsInHand - handPile.Cards.Count);
        if (availableSpace <= 0)
            return;

        await CardPileCmd.Add(returningCards.Take(availableSpace).ToList(), PileType.Hand);
    }
}
