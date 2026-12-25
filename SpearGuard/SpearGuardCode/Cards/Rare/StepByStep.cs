using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Keywords;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 步步为营：1→0C，连携，本回合对对峙目标额外造成 50% 伤害（独立乘区）。连携：抽 1 张牌。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class StepByStep : SpearGuardCardModel, ILinkedCard
{
    public StepByStep() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        WithCostUpgradeBy(-1);
        WithKeywords(SpearGuardKeywords.Linked);
        WithVar("BonusPercent", 50);
        WithVar("LinkedCards", 1);
        WithTips(_ => [HoverTipFactory.FromPower<StandoffPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<StepByStepPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["BonusPercent"].IntValue,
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
