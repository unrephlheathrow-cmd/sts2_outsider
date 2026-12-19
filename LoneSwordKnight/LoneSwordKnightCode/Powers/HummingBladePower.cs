using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Core;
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
/// 嗡鸣剑：每回合首次施加标记时，抽 {Amount} 张牌。
/// </summary>
public sealed class HummingBladePower : LoneSwordPowerModel, IOnMarkApplied
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<MarkPower>()];

    public async Task OnMarkApplied(
        PlayerChoiceContext ctx,
        Player player,
        Creature target,
        int amount,
        CardModel? source)
    {
        if (player.Creature != Owner || Amount <= 0)
            return;

        var tracker = LoneSwordModel.GetTracker(player);
        if (tracker.MarkAppliedThisTurn)
            return;

        tracker.MarkAppliedThisTurn = true;
        Flash();
        await CardPileCmd.Draw(ctx, Amount, player);
    }
}
