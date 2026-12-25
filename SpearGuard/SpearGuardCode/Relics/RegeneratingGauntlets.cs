using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;

namespace SpearGuard.Code.Relics;

/// <summary>
/// 再生护手（商店）：战斗结束时，恢复等于当前覆甲层数的生命。
/// </summary>
[Pool(typeof(SpearGuardRelicPool))]
public sealed class RegeneratingGauntlets : SpearGuardRelicModel
{
    private int _pendingHeal;

    public override RelicRarity Rarity => RelicRarity.Shop;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<PlatingPower>()];

    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();
        _pendingHeal = 0;
    }

    public override Task BeforeCombatStart()
    {
        _pendingHeal = 0;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _pendingHeal = Owner != null ? Owner.Creature.GetPowerAmount<PlatingPower>() : 0;
        return Task.CompletedTask;
    }

    public override async Task AfterCombatVictory(CombatRoom room)
    {
        var heal = _pendingHeal;
        _pendingHeal = 0;

        if (heal > 0 && Owner != null && Owner.Creature.IsAlive)
        {
            Flash();
            await CreatureCmd.Heal(Owner.Creature, heal);
        }
    }
}
