using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 镇静：1C，消耗（敲后去除消耗）。当打出前「计数器」小于30时，获得相当于该计数的格挡（吃敏捷）。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Composure : SpearGuardCardModel
{
    private const int CounterLimitValue = 30;

    public Composure() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithKeyword(CardKeyword.Exhaust, UpgradeType.Remove);
        WithVar("CounterLimit", CounterLimitValue);
        WithCalculatedBlock(0, 1, (card, _) => GetComposureBlockBase(card), ValueProp.Move);
    }

    private static decimal GetComposureBlockBase(CardModel card)
    {
        if (card.Owner == null || !card.IsInCombat)
            return 0m;

        var countBefore = SpearGuardModel.GetCrossTurnPlayCountBeforeCard(card.Owner, card);
        return countBefore < CounterLimitValue ? countBefore : 0m;
    }

    protected override bool ShouldGlowGoldInternal =>
        Owner != null && IsInCombat && SpearGuardModel.GetCrossTurnPlayCountBeforeCard(Owner, this) is > 0 and < CounterLimitValue;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var countBefore = SpearGuardModel.GetCrossTurnPlayCountBeforeCard(Owner, this);
        if (countBefore >= DynamicVars["CounterLimit"].IntValue)
            return;

        await CommonActions.CardBlock(this, DynamicVars.CalculatedBlock, cardPlay);
    }
}
