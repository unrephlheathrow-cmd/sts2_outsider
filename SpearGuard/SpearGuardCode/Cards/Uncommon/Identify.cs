using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 识别：0C，从抽牌堆随机（敲后改为选择）将1张连携牌加入手牌。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Identify : SpearGuardCardModel
{
    public Identify() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithTips(_ => [HoverTipFactory.FromKeyword(SpearGuardKeywords.Linked)]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var drawPile = PileType.Draw.GetPile(Owner);
        var handPile = PileType.Hand.GetPile(Owner);
        if (handPile.Cards.Count >= CardPile.MaxCardsInHand)
            return;

        var linkedInDraw = drawPile.Cards
            .Where(c => c.Keywords.Contains(SpearGuardKeywords.Linked))
            .ToList();
        if (linkedInDraw.Count == 0)
            return;

        if (!IsUpgraded)
        {
            var picked = Owner.RunState.Rng.CombatCardSelection.NextItem(linkedInDraw);
            if (picked != null)
                await CardPileCmd.Add(picked, PileType.Hand);
        }
        else
        {
            var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
            var selected = (await CardSelectCmd.FromCombatPile(
                choiceContext,
                drawPile,
                Owner,
                prefs,
                c => c.Keywords.Contains(SpearGuardKeywords.Linked))).FirstOrDefault();

            if (selected != null)
                await CardPileCmd.Add(selected, PileType.Hand);
        }
    }
}
