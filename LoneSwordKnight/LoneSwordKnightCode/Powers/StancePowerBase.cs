using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Events;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Powers;

public abstract class StancePowerBase : LoneSwordPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public abstract StanceType Stance { get; }

    protected CardModel? SkipBoostCard { get; private set; }
    protected CardModel? KeepAfterCard { get; private set; }

    public void MarkEnteredBy(CardModel? card, int playIndex = -1, bool skipBoost = true)
    {
        KeepAfterCard = card;
        if (skipBoost)
            SkipBoostCard = card;
    }

    protected bool ShouldSkipBoost(CardPlay cardPlay) =>
        SkipBoostCard != null && ReferenceEquals(SkipBoostCard, cardPlay.Card);

    protected bool ShouldKeepAfterPlay(CardPlay cardPlay) =>
        KeepAfterCard != null && ReferenceEquals(KeepAfterCard, cardPlay.Card);

    protected void ClearEnteredGuardsIfMatches(CardPlay cardPlay)
    {
        if (KeepAfterCard != null && ReferenceEquals(KeepAfterCard, cardPlay.Card))
            KeepAfterCard = null;
        if (SkipBoostCard != null && ReferenceEquals(SkipBoostCard, cardPlay.Card))
            SkipBoostCard = null;
    }

    public override Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side == CombatSide.Player && participants.Contains(Owner))
        {
            SkipBoostCard = null;
            KeepAfterCard = null;
        }

        return Task.CompletedTask;
    }
}
