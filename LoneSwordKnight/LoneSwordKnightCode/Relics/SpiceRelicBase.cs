using LoneSwordKnight.Code.Abstract;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace LoneSwordKnight.Code.Relics;

public abstract class SpiceRelicBase : LoneSwordRelicModel
{
    private int _combatCount;

    [SavedProperty]
    public int CombatCount
    {
        get => _combatCount;
        set
        {
            _combatCount = value;
            InvokeDisplayAmountChanged();
            UpdateStatus();
        }
    }

    public override RelicRarity Rarity => RelicRarity.Uncommon;
    public override bool ShowCounter => true;
    public override int DisplayAmount => _combatCount;

    protected abstract CardPoolModel TargetCardPool { get; }

    private void UpdateStatus()
    {
        Status = _combatCount >= 2 ? RelicStatus.Active : RelicStatus.Normal;
    }

    public override Task AfterObtained()
    {
        UpdateStatus();
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        if (Owner.Creature.IsDead
            || CombatManager.Instance.IsAboutToLose
            || !room.CombatState.Enemies.Where(e => e.IsPrimaryEnemy).All(e => e.IsDead))
        {
            return Task.CompletedTask;
        }

        CombatCount++;
        if (CombatCount >= 3)
        {
            CombatCount = 0;
            Flash();
            var options = new CardCreationOptions(
                [TargetCardPool],
                CardCreationSource.Other,
                CardRarityOddsType.Uniform,
                c => c.Type == CardType.Power);
            room.AddExtraReward(Owner, new CardReward(options, 1, Owner));
        }

        return Task.CompletedTask;
    }
}
