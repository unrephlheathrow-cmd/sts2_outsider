using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 天予弗取：3C，连携，此牌若在回合结束时位于手中，你获得3→2层虚弱。连携：抽3张牌。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class GiftRefused : SpearGuardCardModel, ILinkedCard
{
    public GiftRefused() : base(3, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithKeywords(SpearGuardKeywords.Linked);
        WithPower<WeakPower>(3, -1, true);
        WithVar("LinkedCards", 3);
    }

    public override bool HasTurnEndInHandEffect => true;

    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        if (Owner?.Creature is { IsAlive: true } creature && !CombatManager.Instance.IsOverOrEnding)
        {
            var hadWeakBefore = creature.GetPowerAmount<WeakPower>() > 0;
            var weak = await PowerCmd.Apply<WeakPower>(
                choiceContext,
                creature,
                DynamicVars["WeakPower"].IntValue,
                creature,
                this);
            // OnTurnEndInHand runs in phase 1 before WeakPower ticks in phase 2;
            // skip the immediate tick only when WeakPower didn't already exist.
            if (!hadWeakBefore && weak != null)
                weak.SkipNextDurationTick = true;
        }
    }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        Task.CompletedTask;

    public async Task OnLinkedTrigger(
        PlayerChoiceContext choiceContext,
        Player player,
        CardModel triggerSource,
        int linkedCount)
    {
        await CardPileCmd.Draw(choiceContext, DynamicVars["LinkedCards"].IntValue, player);
    }
}
