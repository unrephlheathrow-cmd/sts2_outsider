using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 渐进：2→1C，虚无。每有 15 点计数，回合开始时多抽 1 张牌。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class GradualProgress : SpearGuardCardModel
{
    public GradualProgress() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithCostUpgradeBy(-1);
        WithKeywords(CardKeyword.Ethereal);
        WithVar("CounterStep", GradualProgressPower.CounterStep);
        WithVar("Cards", 1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<GradualProgressPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["Cards"].IntValue,
            Owner.Creature,
            this);
    }
}
