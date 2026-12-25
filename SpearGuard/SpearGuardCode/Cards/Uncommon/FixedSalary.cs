using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 固定薪水：1C，每回合开始时减少5→4层计数（不足则清零），获得1点能量。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class FixedSalary : SpearGuardCardModel
{
    public FixedSalary() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithVar("CounterLoss", 5, -1);
        WithVar("EnergyGain", 1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var gain = DynamicVars["EnergyGain"].IntValue;
        if (DynamicVars["CounterLoss"].IntValue >= FixedSalaryPower.CounterCostPerStack)
        {
            await PowerCmd.Apply<FixedSalaryPower>(
                choiceContext,
                Owner.Creature,
                gain,
                Owner.Creature,
                this);
        }
        else
        {
            await PowerCmd.Apply<FixedSalaryPlusPower>(
                choiceContext,
                Owner.Creature,
                gain,
                Owner.Creature,
                this);
        }
    }
}
