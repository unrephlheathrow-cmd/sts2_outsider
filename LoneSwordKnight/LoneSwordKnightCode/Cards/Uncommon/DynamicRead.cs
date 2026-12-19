using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Keywords;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 动态预测：1C，标记10→14，将弃牌堆中一张牌加上“寻回”。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class DynamicRead : LoneSwordCardModel
{
    public DynamicRead() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithPower<MarkPower>(10, 4, true);
        WithTips(_ => [HoverTipFactory.FromKeyword(LoneSwordKeywords.Retrieve)]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target != null)
            await LoneSwordCmd.ApplyMark(choiceContext, cardPlay.Target, DynamicVars["MarkPower"].IntValue, Owner.Creature, this);

        var discardPile = PileType.Discard.GetPile(Owner);
        if (discardPile.IsEmpty)
            return;

        var hasEligible = discardPile.Cards.Any(c => !c.Keywords.Contains(LoneSwordKeywords.Retrieve));
        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
        var selected = (await CardSelectCmd.FromCombatPile(
            choiceContext,
            discardPile,
            Owner,
            prefs,
            hasEligible ? c => !c.Keywords.Contains(LoneSwordKeywords.Retrieve) : null)).FirstOrDefault();

        if (selected != null && !selected.Keywords.Contains(LoneSwordKeywords.Retrieve))
            selected.AddKeyword(LoneSwordKeywords.Retrieve);
    }
}
