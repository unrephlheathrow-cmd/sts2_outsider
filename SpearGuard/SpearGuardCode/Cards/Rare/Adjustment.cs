using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Keywords;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 调整：1→0C，连携，失去至多 2 层覆甲，抽 3 张牌，给予 2 层对峙。连携：消耗此牌。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Adjustment : SpearGuardCardModel, ILinkedCard, IStandoffApplierCard
{
    public Adjustment() : base(1, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithCostUpgradeBy(-1);
        WithKeywords(SpearGuardKeywords.Linked);
        WithVar("PlatingLoss", 2);
        WithCards(3);
        WithPower<StandoffPower>(2, 0, true);
        WithTips(_ =>
        [
            HoverTipFactory.FromPower<PlatingPower>(),
            HoverTipFactory.FromKeyword(CardKeyword.Exhaust)
        ]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var platingLoss = DynamicVars["PlatingLoss"].IntValue;
        var plating = Owner.Creature.GetPower<PlatingPower>();
        if (plating != null)
        {
            if (plating.Amount <= platingLoss)
                await PowerCmd.Remove(plating);
            else
                await PowerCmd.ModifyAmount(choiceContext, plating, -platingLoss, Owner.Creature, this);
        }

        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);

        if (cardPlay.Target is { IsAlive: true } target)
        {
            await SpearGuardCmd.ApplyStandoff(
                choiceContext,
                target,
                DynamicVars["StandoffPower"].IntValue,
                Owner.Creature,
                this);
        }
    }

    public async Task OnLinkedTrigger(
        PlayerChoiceContext choiceContext,
        Player player,
        CardModel triggerSource,
        int linkedCount)
    {
        if (Pile?.Type == PileType.Hand)
            await CardCmd.Exhaust(choiceContext, this);
    }
}
