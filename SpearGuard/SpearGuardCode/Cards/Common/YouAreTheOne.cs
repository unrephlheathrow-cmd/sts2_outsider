using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 就是你了：0C，消耗（敲后固有），给予目标3层对峙。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class YouAreTheOne : SpearGuardCardModel, IStandoffApplierCard
{
    public YouAreTheOne() : base(0, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithKeywords(CardKeyword.Exhaust);
        WithKeyword(CardKeyword.Innate, UpgradeType.Add);
        WithPower<StandoffPower>(3, 0, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target != null && cardPlay.Target.IsAlive)
        {
            await SpearGuardCmd.ApplyStandoff(
                choiceContext,
                cardPlay.Target,
                DynamicVars["StandoffPower"].IntValue,
                Owner.Creature,
                this);
        }
    }
}
