using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Rooms;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Relics;

/// <summary>
/// 工资卡（稀有）：战斗结束时，获得等于当前计数的金币（至多 25）。
/// </summary>
[Pool(typeof(SpearGuardRelicPool))]
public sealed class PayCard : SpearGuardRelicModel
{
    public const int MaxGold = 25;

    private int _pendingGold;

    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();
        _pendingGold = 0;
    }

    public override Task BeforeCombatStart()
    {
        _pendingGold = 0;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _pendingGold = Owner != null ? Math.Min(MaxGold, SpearGuardModel.GetCrossTurnPlayCount(Owner)) : 0;
        return Task.CompletedTask;
    }

    public override async Task AfterCombatVictory(CombatRoom room)
    {
        var gold = _pendingGold;
        _pendingGold = 0;

        if (gold > 0 && Owner != null && Owner.Creature.IsAlive)
        {
            Flash();
            await PlayerCmd.GainGold(gold, Owner);
        }
    }
}
