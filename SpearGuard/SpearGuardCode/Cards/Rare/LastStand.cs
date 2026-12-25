using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 负隅顽抗：1C，连携，将弃牌堆至多 3→4 张牌加入手牌。连携：获得 8→9 点格挡（吃敏捷）。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class LastStand : SpearGuardCardModel, ILinkedCard
{
    public LastStand() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        WithKeywords(SpearGuardKeywords.Linked);
        WithVar("MaxCards", 3, 1);
        WithBlock(8, 1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var discardPile = PileType.Discard.GetPile(Owner);
        var handPile = PileType.Hand.GetPile(Owner);
        var maxPick = Math.Min(
            DynamicVars["MaxCards"].IntValue,
            Math.Min(Math.Max(0, CardPile.MaxCardsInHand - handPile.Cards.Count), discardPile.Cards.Count));
        if (maxPick <= 0)
            return;

        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 0, maxPick);
        var chosen = (await CardSelectCmd.FromCombatPile(
            choiceContext,
            discardPile,
            Owner,
            prefs)).ToList();

        if (chosen.Count > 0)
            await CardPileCmd.Add(chosen, PileType.Hand);
    }

    public async Task OnLinkedTrigger(
        PlayerChoiceContext choiceContext,
        Player player,
        CardModel triggerSource,
        int linkedCount)
    {
        await CreatureCmd.GainBlock(player.Creature, DynamicVars.Block.BaseValue, ValueProp.Move, null);
    }
}
