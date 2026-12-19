using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Core;
using LoneSwordKnight.Code.Events;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 喘息：每回合首次切换姿态时，获得 {Amount} 点能量。
/// </summary>
public sealed class CatchBreathPower : LoneSwordPowerModel, IOnStanceChanged
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public async Task OnStanceChanged(
        PlayerChoiceContext ctx,
        Player player,
        StanceType oldStance,
        StanceType newStance,
        CardModel? source)
    {
        if (player.Creature != Owner || Amount <= 0 || oldStance == newStance)
            return;

        var tracker = LoneSwordModel.GetTracker(player);
        if (tracker.CatchBreathTriggeredThisTurn)
            return;

        tracker.CatchBreathTriggeredThisTurn = true;
        Flash();
        await PlayerCmd.GainEnergy(Amount, player);
    }
}
