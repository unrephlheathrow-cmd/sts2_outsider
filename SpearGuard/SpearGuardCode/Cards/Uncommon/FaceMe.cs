using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 面对我：1C，消耗（敲后取消），给予目标2层对峙、2层虚弱。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class FaceMe : SpearGuardCardModel, IStandoffApplierCard
{
    public FaceMe() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithKeyword(CardKeyword.Exhaust, UpgradeType.Remove);
        WithPower<StandoffPower>(2, 0, true);
        WithPower<WeakPower>(2, 0, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target == null || !cardPlay.Target.IsAlive)
            return;

        await SpearGuardCmd.ApplyStandoff(
            choiceContext,
            cardPlay.Target,
            DynamicVars["StandoffPower"].IntValue,
            Owner.Creature,
            this);

        if (cardPlay.Target.IsAlive)
        {
            await PowerCmd.Apply<WeakPower>(
                choiceContext,
                cardPlay.Target,
                DynamicVars["WeakPower"].IntValue,
                Owner.Creature,
                this);
        }
    }
}
