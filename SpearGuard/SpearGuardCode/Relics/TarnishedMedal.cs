using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Relics;

/// <summary>
/// 蒙尘勋章（初始遗物）：每场战斗开始时获得 4 层覆甲；并显示本场战斗的跨回合全局出牌计数。
/// 注：全局计数器实际由 SpearGuardModel 独立维护，即使替换或失去此遗物也不影响卡牌读取。
/// </summary>
[Pool(typeof(SpearGuardRelicPool))]
public sealed class TarnishedMedal : SpearGuardRelicModel, ICounterDisplayRelic
{
    public const int StartingPlating = 4;

    public override RelicRarity Rarity => RelicRarity.Starter;

    public override bool ShowCounter => true;

    public override int DisplayAmount => Owner != null ? SpearGuardModel.GetCrossTurnPlayCount(Owner) : 0;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<PlatingPower>()];

    public void NotifyCounterChanged()
    {
        InvokeDisplayAmountChanged();
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner || player.PlayerCombatState is not { TurnNumber: 1 })
            return;

        Flash();
        await PowerCmd.Apply<PlatingPower>(choiceContext, Owner.Creature, StartingPlating, Owner.Creature, null);
        InvokeDisplayAmountChanged();
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }
}
