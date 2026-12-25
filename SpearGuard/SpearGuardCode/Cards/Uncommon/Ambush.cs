using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 突袭：3→2C，计数器为10的正倍数时费用减2；随机施加3层对峙、3层易伤、3层虚弱（各自分别随机选敌）。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Ambush : SpearGuardCardModel, IStandoffApplierCard
{
    public const int CounterDivisor = 10;
    public const decimal CostReduction = 2m;

    public Ambush() : base(3, CardType.Skill, CardRarity.Uncommon, TargetType.RandomEnemy)
    {
        WithCostUpgradeBy(-1);
        WithVar("CounterDivisor", CounterDivisor);
        WithVar("CostReduction", (int)CostReduction);
        WithPower<StandoffPower>(3, 0, true);
        WithPower<VulnerablePower>(3, 0, true);
        WithPower<WeakPower>(3, 0, true);
    }

    private Creature? PickRandomOpponent()
    {
        var opponents = Owner.GetAllOpponents();
        return opponents.Count == 0 ? null : Owner.RunState.Rng.CombatTargets.NextItem(opponents);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (PickRandomOpponent() is { IsAlive: true } t1)
        {
            await SpearGuardCmd.ApplyStandoff(
                choiceContext,
                t1,
                DynamicVars["StandoffPower"].IntValue,
                Owner.Creature,
                this);
        }

        if (PickRandomOpponent() is { IsAlive: true } t2)
        {
            await PowerCmd.Apply<VulnerablePower>(
                choiceContext,
                t2,
                DynamicVars["VulnerablePower"].IntValue,
                Owner.Creature,
                this);
        }

        if (PickRandomOpponent() is { IsAlive: true } t3)
        {
            await PowerCmd.Apply<WeakPower>(
                choiceContext,
                t3,
                DynamicVars["WeakPower"].IntValue,
                Owner.Creature,
                this);
        }
    }
}
