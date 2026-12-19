using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 驾轻就熟：1C，连携，下回合多抽3张牌。连携：抽1→2张牌。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class WellPracticed : SpearGuardCardModel, ILinkedCard
{
    public WellPracticed() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithKeywords(SpearGuardKeywords.Linked);
        WithPower<DrawCardsNextTurnPower>(3, 0, true);
        WithVar("LinkedCards", 1, 1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<DrawCardsNextTurnPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["DrawCardsNextTurnPower"].IntValue,
            Owner.Creature,
            this);
    }

    public async Task OnLinkedTrigger(
        PlayerChoiceContext choiceContext,
        Player player,
        CardModel triggerSource,
        int linkedCount)
    {
        await CardPileCmd.Draw(choiceContext, DynamicVars["LinkedCards"].IntValue, player);
    }
}
