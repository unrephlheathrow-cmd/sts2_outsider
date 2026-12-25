using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 因势利导+：计数为 10 的正倍数时，可免费打出手牌。
/// </summary>
public sealed class GoWithMomentumPlusPower : SpearGuardPowerModel
{
    public const int CounterDivisor = 10;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override bool TryModifyEnergyCostInCombatLate(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        if (card.Owner?.Creature == Owner
            && card.Pile?.Type is PileType.Hand or PileType.Play
            && !card.EnergyCost.CostsX
            && !card.Keywords.Contains(CardKeyword.Unplayable)
            && Amount > 0
            && Owner.Player is { } player
            && SpearGuardModel.IsCounterBeforeCardMultipleOf(player, card, CounterDivisor))
        {
            modifiedCost = 0m;
            return true;
        }

        modifiedCost = originalCost;
        return false;
    }
}
