using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 战略打击：6→5C，打击，连携，造成 20 点伤害，抽 3 张牌。连携：抽 1 张牌，此牌耗能减 1。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class StrategicStrike : SpearGuardCardModel, ILinkedCard
{
    public StrategicStrike() : base(6, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithCostUpgradeBy(-1);
        WithTags(CardTag.Strike);
        WithKeywords(SpearGuardKeywords.Linked);
        WithDamage(20, 0);
        WithCards(3);
        WithVar("LinkedCards", 1);
        WithVar("CostReduction", 1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_heavy_blunt")
            .Execute(choiceContext);

        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);
    }

    public async Task OnLinkedTrigger(
        PlayerChoiceContext choiceContext,
        Player player,
        CardModel triggerSource,
        int linkedCount)
    {
        await CardPileCmd.Draw(choiceContext, DynamicVars["LinkedCards"].IntValue, player);
        EnergyCost.AddThisCombat(-DynamicVars["CostReduction"].IntValue);
    }
}
