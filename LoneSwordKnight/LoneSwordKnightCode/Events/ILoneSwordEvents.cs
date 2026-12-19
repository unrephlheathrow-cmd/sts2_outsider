using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Events;

public enum StanceType
{
    None = 0,
    Forehand = 1,
    Backhand = 2,
    TwoHanded = 3
}

public interface IOnStanceChanged
{
    Task OnStanceChanged(
        PlayerChoiceContext ctx,
        Player player,
        StanceType oldStance,
        StanceType newStance,
        CardModel? source);
}

public interface IOnMarkApplied
{
    Task OnMarkApplied(
        PlayerChoiceContext ctx,
        Player player,
        Creature target,
        int amount,
        CardModel? source);
}

public interface IOnMarkTriggered
{
    Task OnMarkTriggered(
        PlayerChoiceContext ctx,
        Player player,
        Creature target,
        int damageAmount,
        CardModel? source);
}
