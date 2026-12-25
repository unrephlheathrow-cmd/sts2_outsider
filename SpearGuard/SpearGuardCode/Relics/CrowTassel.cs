using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Relics;

/// <summary>
/// 鸦缨（罕见）：每当你对敌人施加「对峙」时，获得 3 点格挡。
/// </summary>
[Pool(typeof(SpearGuardRelicPool))]
public sealed class CrowTassel : SpearGuardRelicModel
{
    public const int BlockGain = 3;

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StandoffPower>(),
        HoverTipFactory.Static(StaticHoverTip.Block)
    ];

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (power is not StandoffPower
            || amount <= 0m
            || Owner == null
            || applier != Owner.Creature
            || power.Owner is not { IsEnemy: true }
            || !Owner.Creature.IsAlive
            || CombatManager.Instance.IsOverOrEnding)
            return;

        Flash();
        await CreatureCmd.GainBlock(Owner.Creature, BlockGain, ValueProp.Unpowered, null);
    }
}
