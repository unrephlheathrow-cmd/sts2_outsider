using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Potions;

/// <summary>
/// 对峙药水（普通）：施加 3 层对峙。
/// </summary>
[Pool(typeof(SpearGuardPotionPool))]
public sealed class StandoffPotion : SpearGuardPotionModel
{
    private static readonly Color SteelSplash = new(0.68f, 0.72f, 0.76f);

    public override PotionRarity Rarity => PotionRarity.Common;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.AnyEnemy;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<StandoffPower>(3m)
    ];

    public override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StandoffPower>()
    ];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        AssertValidForTargetedPotion(target);
        if (target == null)
            return;

        NCombatRoom.Instance?.PlaySplashVfx(target, SteelSplash);
        await SpearGuardCmd.ApplyStandoff(
            choiceContext,
            target,
            DynamicVars["StandoffPower"].IntValue,
            Owner.Creature,
            null);
    }
}
