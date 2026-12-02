using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ShoreMagician.Code.Abstract;
using ShoreMagician.Code.Character;
using ShoreMagician.Code.Extensions;

namespace ShoreMagician.Code.Cards.Uncommon;

[Pool(typeof(ShoreMagicianCardPool))]
public sealed class SeaBreezeCirculation : ShoreMagicianCardModel
{
    public SeaBreezeCirculation() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
    {
        WithDamage(5, 3);
        WithVars(
            new CalculationBaseVar(0m),
            new CalculationExtraVar(1m),
            new CalculatedHitCountVar("CalculatedHits")
                .WithMultiplier((card, _) => card.Owner?.GetHand().Count(c => c != card && c.Enchantment == null) ?? 0));
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var unenchanted = Owner.GetHand().Where(c => c != this && c.Enchantment == null).ToList();
        var exhaustedCount = 0;

        foreach (var card in unenchanted)
        {
            if (card.Pile?.Type != PileType.Hand)
                continue;

            await CardCmd.Exhaust(choiceContext, card);
            exhaustedCount++;
        }

        if (exhaustedCount > 0)
        {
            await CommonActions.CardAttack(this, cardPlay)
                .WithHitCount(exhaustedCount)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }
    }
}
