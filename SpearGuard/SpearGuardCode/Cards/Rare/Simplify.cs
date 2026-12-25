using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 简化：1→0C，消耗，选择手牌中 1 张无连携的攻击/技能牌（非 X 费），将其主动效果转为连携效果。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Simplify : SpearGuardCardModel
{
    public Simplify() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        WithCostUpgradeBy(-1);
        WithKeywords(CardKeyword.Exhaust);
        WithTips(_ => [HoverTipFactory.FromKeyword(SpearGuardKeywords.Linked)]);
    }

    private bool IsValidCandidate(CardModel card) =>
        !ReferenceEquals(card, this)
        && !card.Keywords.Contains(SpearGuardKeywords.Linked)
        && (card.Type == CardType.Attack || card.Type == CardType.Skill)
        && !card.EnergyCost.CostsX;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!Owner.GetHand().Any(IsValidCandidate))
            return;

        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
        var selected = (await CardSelectCmd.FromHand(
            choiceContext,
            Owner,
            prefs,
            IsValidCandidate,
            this)).FirstOrDefault();

        if (selected != null)
            SpearGuardModel.SimplifyCard(selected);
    }
}
