using BaseLib.Abstracts;
using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Extensions;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 尘嚣俱上：2C，选择手中两张牌消耗，给其余手牌附加“虚无”并弃置，敲后保留。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class AllDustRises : LoneSwordCardModel
{
    public AllDustRises() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithKeyword(CardKeyword.Retain, UpgradeType.Add);
        WithVar("ExhaustCount", 2);
        WithTips(_ =>
        [
            HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
            HoverTipFactory.FromKeyword(CardKeyword.Ethereal)
        ]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var hand = Owner.GetHand().Where(c => c != this).ToList();
        var exhaustCount = Math.Min(DynamicVars["ExhaustCount"].IntValue, hand.Count);
        if (exhaustCount > 0)
        {
            var prefs = new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, exhaustCount);
            var selected = (await CardSelectCmd.FromHand(choiceContext, Owner, prefs, c => c != this, this)).ToList();
            foreach (var card in selected)
                await CardCmd.Exhaust(choiceContext, card);
        }

        var remaining = Owner.GetHand().Where(c => c != this).ToList();
        if (remaining.Count == 0)
            return;

        foreach (var card in remaining)
        {
            if (!card.Keywords.Contains(CardKeyword.Ethereal))
                card.AddKeyword(CardKeyword.Ethereal);
        }

        await CardCmd.Discard(choiceContext, remaining);
    }
}
