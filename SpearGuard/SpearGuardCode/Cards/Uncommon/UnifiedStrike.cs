using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 一体打击：2C，打击，造成9点伤害；本场战斗每触发1张连携牌，额外造成4→6点伤害。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class UnifiedStrike : SpearGuardCardModel
{
    public UnifiedStrike() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithTags(CardTag.Strike);
        WithCalculatedDamage(9, 4, (card, _) => GetLinkedTriggerCount(card), ValueProp.Move, 0, 2);
        WithTips(_ => [HoverTipFactory.FromKeyword(SpearGuardKeywords.Linked)]);
    }

    private static decimal GetLinkedTriggerCount(CardModel card)
    {
        if (card.Owner == null || !card.IsInCombat)
            return 0m;

        return SpearGuardModel.GetTotalLinkedCardsTriggeredInCombat(card.Owner);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay, cardPlay.Target, DynamicVars.CalculatedDamage)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
}
