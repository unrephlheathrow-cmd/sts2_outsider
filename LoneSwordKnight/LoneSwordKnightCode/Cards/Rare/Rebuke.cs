using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Extensions;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 喝斥：1C，抽3→4，弃2，每弃一张带有词条的牌，降低所有敌人3点力量。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class Rebuke : LoneSwordCardModel
{
    public Rebuke() : base(1, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
    {
        WithCards(3, 1);
        WithVar("DiscardCount", 2);
        WithVar("StrengthLoss", 3);
        WithTips(_ => [HoverTipFactory.FromPower<StrengthPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);

        var hand = Owner.GetHand();
        var discardCount = Math.Min(DynamicVars["DiscardCount"].IntValue, hand.Count);
        if (discardCount <= 0)
            return;

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, discardCount);
        var selected = (await CardSelectCmd.FromHandForDiscard(choiceContext, Owner, prefs, null, this)).ToList();
        if (selected.Count == 0)
            return;

        var keywordCount = selected.Count(c => c.HasSpecialKeyword());
        await CardCmd.Discard(choiceContext, selected);

        if (keywordCount <= 0)
            return;

        var enemies = Owner.GetAllOpponents();
        if (enemies.Count == 0)
            return;

        var totalLoss = keywordCount * DynamicVars["StrengthLoss"].IntValue;
        await PowerCmd.Apply<StrengthPower>(choiceContext, enemies, -totalLoss, Owner.Creature, this);
    }
}
