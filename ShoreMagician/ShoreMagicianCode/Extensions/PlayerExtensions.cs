using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using ShoreMagician.Code.Powers;

namespace ShoreMagician.Code.Extensions;

public static class PlayerExtensions
{
    public static IReadOnlyList<CardModel> GetHand(this Player player) =>
        CardPile.Get(PileType.Hand, player)?.Cards ?? [];

    public static IReadOnlyList<CardModel> GetDiscardPile(this Player player) =>
        CardPile.Get(PileType.Discard, player)?.Cards ?? [];

    public static IReadOnlyList<CardModel> GetDrawPile(this Player player) =>
        CardPile.Get(PileType.Draw, player)?.Cards ?? [];

    public static IReadOnlyList<CardModel> GetExhaustPile(this Player player) =>
        CardPile.Get(PileType.Exhaust, player)?.Cards ?? [];

    public static IReadOnlyList<CardModel> GetDeckPile(this Player player) =>
        CardPile.Get(PileType.Deck, player)?.Cards ?? [];

    public static IReadOnlyList<Creature> GetAllOpponents(this Player player) =>
        player.Creature.CombatState?
            .GetOpponentsOf(player.Creature)
            .Where(c => c.IsHittable)
            .ToArray()
        ?? [];

    public static int GetMagicPowerAmount(this Player player)
    {
        var perm = player.Creature.GetPowerAmount<MagicPower>();
        var temp = player.Creature.GetPowerAmount<TempMagicPower>();
        return Math.Max(0, perm + temp);
    }
}
