using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 故伎重施：1→0C，自选弃牌堆中的1张牌加入手牌，自身获得1层虚弱（弃牌堆为空时仍获得虚弱）。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class OldTrick : SpearGuardCardModel
{
    public OldTrick() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithCostUpgradeBy(-1);
        WithPower<WeakPower>(1, 0, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var discardPile = PileType.Discard.GetPile(Owner);
        var handPile = PileType.Hand.GetPile(Owner);
        if (!discardPile.IsEmpty && handPile.Cards.Count < CardPile.MaxCardsInHand)
        {
            var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
            var selected = (await CardSelectCmd.FromCombatPile(
                choiceContext,
                discardPile,
                Owner,
                prefs)).FirstOrDefault();

            if (selected != null)
                await CardPileCmd.Add(selected, PileType.Hand);
        }

        await PowerCmd.Apply<WeakPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["WeakPower"].IntValue,
            Owner.Creature,
            this);
    }
}
