using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;

namespace SpearGuard.Code.Relics;

/// <summary>
/// 修车手册（罕见）：每 3 场战斗，将 1 张故障机器人的能力牌加入卡牌奖励。
/// </summary>
[Pool(typeof(SpearGuardRelicPool))]
public sealed class RepairManual : SpearGuardRelicModel
{
    public const int CombatsPerTrigger = 3;

    private int _combatsSeen;
    private bool _isInTriggeringCombat;

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override bool ShowCounter => true;

    public override int DisplayAmount => CombatsSeen % CombatsPerTrigger;

    [SavedProperty]
    public int CombatsSeen
    {
        get => _combatsSeen;
        set
        {
            AssertMutable();
            _combatsSeen = value;
            InvokeDisplayAmountChanged();
        }
    }

    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();
        _isInTriggeringCombat = false;
    }

    public override Task BeforeCombatStart()
    {
        Status = CombatsSeen % CombatsPerTrigger == CombatsPerTrigger - 1
            ? RelicStatus.Active
            : RelicStatus.Normal;
        return Task.CompletedTask;
    }

    public override Task BeforeCombatRewardOffered(RewardsSet rewards, CombatRoom room)
    {
        if (rewards.Player != Owner || !rewards.Rewards.OfType<CardReward>().Any())
            return Task.CompletedTask;

        CombatsSeen++;
        _isInTriggeringCombat = CombatsSeen % CombatsPerTrigger == 0;
        if (_isInTriggeringCombat)
        {
            Flash();
            Status = RelicStatus.Normal;
        }

        return Task.CompletedTask;
    }

    public override bool TryModifyCardRewardOptions(
        Player player,
        List<CardCreationResult> cardRewardOptions,
        CardCreationOptions creationOptions)
    {
        if (player != Owner
            || !_isInTriggeringCombat
            || creationOptions.Source != CardCreationSource.Encounter
            || creationOptions.Flags.HasFlag(CardCreationFlags.NoModifyHooks)
            || creationOptions.Flags.HasFlag(CardCreationFlags.NoCardPoolModifications))
            return false;

        _isInTriggeringCombat = false;

        var defectPowerOptions = new CardCreationOptions(
                [ModelDb.CardPool<DefectCardPool>()],
                CardCreationSource.Other,
                creationOptions.RarityOdds,
                c => c.Type == CardType.Power)
            .WithFlags(CardCreationFlags.NoModifyHooks | CardCreationFlags.NoCardPoolModifications);

        var extra = CardFactory.CreateForReward(player, 1, defectPowerOptions).FirstOrDefault();
        if (extra == null)
            return false;

        var result = new CardCreationResult(extra.Card);
        result.ModifyCard(extra.Card, this);
        cardRewardOptions.Add(result);
        return true;
    }
}
