using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 推进：1C，获得7→9点格挡，给予目标2层对峙。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Advance : SpearGuardCardModel, IStandoffApplierCard
{
    public Advance() : base(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithBlock(7, 2);
        WithPower<StandoffPower>(2, 0, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardBlock(this, cardPlay);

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
