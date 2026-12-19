using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Events;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 三尖放血：触发标记时，抽 {Amount} 张牌。
/// </summary>
public sealed class TriPointBleedPower : LoneSwordPowerModel, IOnMarkTriggered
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

        Flash();
        await CardPileCmd.Draw(ctx, Amount, player);
    }
}
