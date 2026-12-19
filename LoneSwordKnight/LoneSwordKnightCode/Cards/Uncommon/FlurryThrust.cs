using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Extensions;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 纷繁刺击：1C，打10→13，抽相当于手中带有特殊词条牌数的牌，然后弃一张牌。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class FlurryThrust : LoneSwordCardModel
{
    public FlurryThrust() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithDamage(10, 3);
        WithVar("DiscardCount", 1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        var drawCount = Owner.GetHand().Count(c => c != this && c.HasSpecialKeyword());
        if (drawCount > 0)
            await CardPileCmd.Draw(choiceContext, drawCount, Owner);

        var hand = Owner.GetHand();
        var discardCount = Math.Min(DynamicVars["DiscardCount"].IntValue, hand.Count);
        if (discardCount <= 0)
            return;

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, discardCount);
        var selected = (await CardSelectCmd.FromHandForDiscard(choiceContext, Owner, prefs, null, this)).ToList();
        if (selected.Count > 0)
            await CardCmd.Discard(choiceContext, selected);
    }
}
