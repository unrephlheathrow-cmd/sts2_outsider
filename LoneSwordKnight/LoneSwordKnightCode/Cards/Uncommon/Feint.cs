using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 佯动：0C，随机打3→5，若打中标记目标，抽2弃1。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class Feint : LoneSwordCardModel
{
    public Feint() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.RandomEnemy)
    {
        WithDamage(3, 2);
        WithCards(2);
        WithVar("DiscardCount", 1);
        WithTips(_ => [HoverTipFactory.FromPower<MarkPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var markedEnemies = Owner.GetAllOpponents()
            .Where(e => e.GetMarkAmount() > 0)
            .ToHashSet();

        var result = await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        var hitMarked = result.Results.SelectMany(list => list).Any(r => markedEnemies.Contains(r.Receiver));
        if (!hitMarked)
            return;

        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);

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
