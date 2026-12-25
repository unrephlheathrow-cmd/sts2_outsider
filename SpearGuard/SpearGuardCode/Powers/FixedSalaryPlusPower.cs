using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 固定薪水+：每回合开始时，减少 4 层计数（不足则清零），获得 {Amount} 点能量。
/// </summary>
public sealed class FixedSalaryPlusPower : SpearGuardPowerModel
{
    public const int CounterCostPerStack = 4;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner || !Owner.IsAlive || CombatManager.Instance.IsOverOrEnding || Amount <= 0)
            return;

        Flash();
        SpearGuardModel.ModifyCrossTurnPlayCount(player, -CounterCostPerStack * Amount);
        await PlayerCmd.GainEnergy(Amount, player);
    }
}
