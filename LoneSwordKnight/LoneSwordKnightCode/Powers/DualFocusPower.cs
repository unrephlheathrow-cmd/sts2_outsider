using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 一心二用：触发标记时，对目标以外的所有敌人造成 {Amount} 点伤害。
/// </summary>
public sealed class DualFocusPower : LoneSwordPowerModel, IOnMarkTriggered
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<MarkPower>()];

    public async Task OnMarkTriggered(
        PlayerChoiceContext ctx,
        Player player,
        Creature target,
        int damageAmount,
        CardModel? source)
    {
        if (player.Creature != Owner || Amount <= 0)
            return;

        var otherEnemies = player.GetAllOpponents()
            .Where(e => e != target)
            .ToList();

        if (otherEnemies.Count == 0)
            return;

        Flash();
        await CreatureCmd.Damage(ctx, otherEnemies, Amount, ValueProp.Unpowered, Owner, source, null);
    }
}
