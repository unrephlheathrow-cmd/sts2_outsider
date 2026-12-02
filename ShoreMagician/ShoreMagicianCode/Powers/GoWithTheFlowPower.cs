using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using ShoreMagician.Code.Abstract;
using ShoreMagician.Code.Events;

namespace ShoreMagician.Code.Powers;

public sealed class GoWithTheFlowPower : ShoreMagicianPowerModel, IOnCardTransformed
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public Task OnCardTransformed(PlayerChoiceContext ctx, Player player, CardModel originalCard, CardModel? newCard, CardModel? source)
    {
        if (player.Creature != Owner || newCard == null || Amount <= 0)
            return Task.CompletedTask;

        if (!newCard.EnergyCost.CostsX && newCard.EnergyCost.GetWithModifiers(CostModifiers.None) >= 0)
        {
            Flash();
            newCard.EnergyCost.AddUntilPlayed(-Amount);
        }

        return Task.CompletedTask;
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == Owner.Side && participants.Contains(Owner))
            await PowerCmd.Remove(this);
    }
}
