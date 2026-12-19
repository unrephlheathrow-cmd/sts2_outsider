using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 决斗礼仪：接下来的 {Amount} 个回合开始时，切入正手姿态。
/// </summary>
public sealed class DuelEtiquettePower : LoneSwordPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ForehandStancePower>()];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner || Amount <= 0)
            return;

        Flash();
        await LoneSwordCmd.EnterStance(choiceContext, player, StanceType.Forehand);
        await PowerCmd.Decrement(this);
    }
}
