using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 穿插动作：1C，消耗（敲后取消），选择手牌中1张非连携牌，为其添加「连携：抽2张牌」。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Interlace : SpearGuardCardModel
{
    public Interlace() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithKeyword(CardKeyword.Exhaust, UpgradeType.Remove);
        WithVar("LinkedDraw", 2);
        WithTips(_ => [HoverTipFactory.FromKeyword(SpearGuardKeywords.Linked)]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var hasValidTarget = Owner.GetHand()
            .Any(c => !ReferenceEquals(c, this) && !c.Keywords.Contains(SpearGuardKeywords.Linked));
        if (!hasValidTarget)
            return;

        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
        var selected = (await CardSelectCmd.FromHand(
            choiceContext,
            Owner,
            prefs,
            c => !ReferenceEquals(c, this) && !c.Keywords.Contains(SpearGuardKeywords.Linked),
            this)).FirstOrDefault();

        if (selected != null)
            SpearGuardModel.GrantLinkedDraw(selected, DynamicVars["LinkedDraw"].IntValue);
    }
}
