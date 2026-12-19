using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Extensions;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 翩若惊鸿：正手与侧手相互直接转换时（不经由默认姿态），抽 {Amount} 张牌并弃 1 张牌。
/// </summary>
public sealed class GracefulSwanPower : LoneSwordPowerModel, IOnStanceChanged
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<ForehandStancePower>(),
        HoverTipFactory.FromPower<BackhandStancePower>()
    ];

    public async Task OnStanceChanged(
        PlayerChoiceContext ctx,
        Player player,
        StanceType oldStance,
        StanceType newStance,
        CardModel? source)
    {
        if (player.Creature != Owner || Amount <= 0)
            return;

        var isDirectSwitch =
            (oldStance == StanceType.Forehand && newStance == StanceType.Backhand) ||
            (oldStance == StanceType.Backhand && newStance == StanceType.Forehand);

        if (!isDirectSwitch)
            return;

        Flash();
        await CardPileCmd.Draw(ctx, Amount, player);

        var hand = player.GetHand();
        if (hand.Count == 0)
            return;

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 1);
        var selected = (await CardSelectCmd.FromHandForDiscard(ctx, player, prefs, null, this)).ToList();
        if (selected.Count > 0)
            await CardCmd.Discard(ctx, selected);
    }
}
