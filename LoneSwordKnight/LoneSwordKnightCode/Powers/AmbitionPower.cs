using LoneSwordKnight.Code.Abstract;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 野望：回合开始时，从弃牌堆随机将 {Amount} 张牌加入你的手牌。
/// </summary>
public sealed class AmbitionPower : LoneSwordPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner || Amount <= 0)
            return;

        var discardPile = PileType.Discard.GetPile(player);
        var handPile = PileType.Hand.GetPile(player);
        var movedAny = false;

        for (var i = 0; i < Amount; i++)
        {
            if (discardPile.IsEmpty || handPile.Cards.Count >= CardPile.MaxCardsInHand)
                break;

            var chosen = player.RunState.Rng.CombatCardGeneration.NextItem(discardPile.Cards);
            if (chosen == null)
                break;

            await CardPileCmd.Add(chosen, PileType.Hand);
            movedAny = true;
        }

        if (movedAny)
            Flash();
    }
}
