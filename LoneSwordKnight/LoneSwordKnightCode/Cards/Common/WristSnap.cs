using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Extensions;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace LoneSwordKnight.Code.Cards.Common;

/// <summary>
/// 甩腕抽击：2C，抽3张牌，弃3张牌，每弃一张攻击牌，对目标造成一次8→10伤害。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class WristSnap : LoneSwordCardModel
{
    public WristSnap() : base(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithDamage(8, 2);
        WithCards(3);
        WithVar("DiscardCount", 3);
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

        var attackCount = selected.Count(c => c.Type == CardType.Attack);
        await CardCmd.Discard(choiceContext, selected);

        if (attackCount > 0 && cardPlay.Target != null && (cardPlay.Target.IsAlive || LoneSwordCmd.IsExpandedToAllEnemies(Owner.Creature, this)))
        {
            await CommonActions.CardAttack(this, cardPlay)
                .WithHitCount(attackCount)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }
    }
}
