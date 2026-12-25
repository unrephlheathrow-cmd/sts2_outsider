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
/// 终身编制（蒙尘勋章的欧洛巴斯之触升级版）：每场战斗开始时获得 6 层覆甲并显示跨回合出牌计数；
/// 战斗结束时若计数小于 25，恢复 5 点生命。
/// </summary>
[Pool(typeof(SpearGuardRelicPool))]
public sealed class PermanentTenure : SpearGuardRelicModel, ICounterDisplayRelic
{
    public const int StartingPlating = 6;
    public const int HealCounterThreshold = 25;
    public const int HealAmount = 5;

    private int _lastCombatPlayCount;
    private bool _hasPendingVictoryCheck;

    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool ShowCounter => true;

    public override int DisplayAmount => Owner != null ? SpearGuardModel.GetCrossTurnPlayCount(Owner) : 0;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<PlatingPower>()];

    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();
        _lastCombatPlayCount = 0;
        _hasPendingVictoryCheck = false;
    }

    public void NotifyCounterChanged()
    {
        InvokeDisplayAmountChanged();
    }

    public override Task BeforeCombatStart()
    {
        _lastCombatPlayCount = 0;
        _hasPendingVictoryCheck = false;
        return Task.CompletedTask;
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
        if (Owner != null)
        {
            _lastCombatPlayCount = SpearGuardModel.GetCrossTurnPlayCount(Owner);
            _hasPendingVictoryCheck = true;
        }
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override async Task AfterCombatVictory(CombatRoom room)
    {
        var shouldHeal = _hasPendingVictoryCheck && _lastCombatPlayCount < HealCounterThreshold;
        _hasPendingVictoryCheck = false;
        _lastCombatPlayCount = 0;

        if (shouldHeal && Owner != null && Owner.Creature.IsAlive)
        {
            Flash();
            await CreatureCmd.Heal(Owner.Creature, HealAmount);
        }
    }
}
