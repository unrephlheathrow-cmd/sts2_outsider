using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 无影刺击：1C，造成8点伤害。打出前的计数器每有5层，额外造成4→6点伤害。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class ShadowlessThrust : SpearGuardCardModel
{
    private const int StepSize = 5;

    public ShadowlessThrust() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithVar("CounterStep", StepSize);
        WithCalculatedDamage(8, 4, (card, _) => GetCounterSteps(card), ValueProp.Move, 0, 2);
    }

    private static decimal GetCounterSteps(CardModel card)
    {
        if (card.Owner == null || !card.IsInCombat)
            return 0m;

        return SpearGuardModel.GetCrossTurnPlayCountBeforeCard(card.Owner, card) / StepSize;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay, cardPlay.Target, DynamicVars.CalculatedDamage)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
}
