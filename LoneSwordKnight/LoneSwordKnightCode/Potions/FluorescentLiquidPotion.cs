using BaseLib.Utils;
using Godot;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace LoneSwordKnight.Code.Potions;

/// <summary>
/// 荧光液体（罕见）：给予35层标记。
/// </summary>
[Pool(typeof(LoneSwordKnightPotionPool))]
public sealed class FluorescentLiquidPotion : LoneSwordPotionModel
{
    private static readonly Color GoldSplash = new(0.95f, 0.85f, 0.25f);

    public override PotionRarity Rarity => PotionRarity.Uncommon;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.AnyEnemy;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<MarkPower>(35m)
    ];

    public override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<MarkPower>()
    ];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        AssertValidForTargetedPotion(target);
        if (target == null)
            return;

        NCombatRoom.Instance?.PlaySplashVfx(target, GoldSplash);
        await LoneSwordCmd.ApplyMark(choiceContext, target, DynamicVars["MarkPower"].IntValue, Owner.Creature, null);
    }
}
