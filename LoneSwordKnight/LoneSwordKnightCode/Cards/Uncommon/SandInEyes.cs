using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Cards.Token;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Extensions;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 扬沙障目：1C，弃3→2张牌，给予目标2层虚弱并将一张“破绽”加入手牌。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class SandInEyes : LoneSwordCardModel
{
    public SandInEyes() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithVar("DiscardCount", 3, -1);
        WithPower<WeakPower>(2, 0, true);
        WithTips(_ => [HoverTipFactory.FromCard<Flaw>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var hand = Owner.GetHand();
        var discardCount = Math.Min(DynamicVars["DiscardCount"].IntValue, hand.Count);
        if (discardCount > 0)
        {
            var prefs = new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, discardCount);
            var selected = (await CardSelectCmd.FromHandForDiscard(choiceContext, Owner, prefs, null, this)).ToList();
            if (selected.Count > 0)
                await CardCmd.Discard(choiceContext, selected);
        }

        if (cardPlay.Target != null && cardPlay.Target.IsAlive)
            await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target, DynamicVars["WeakPower"].IntValue, Owner.Creature, this);

        if (CombatState != null)
        {
            var flaw = CombatState.CreateCard<Flaw>(Owner);
            await CardPileCmd.AddGeneratedCardToCombat(flaw, PileType.Hand, Owner, CardPilePosition.Bottom);
        }
    }
}
