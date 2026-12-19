using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Extensions;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 密令：回合开始时，选择手牌中 {Amount} 张牌升级。
/// </summary>
public sealed class SecretOrderPower : LoneSwordPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner || Amount <= 0)
            return;

        var upgradable = player.GetHand().Where(c => c.IsUpgradable).ToList();
        if (upgradable.Count == 0)
            return;

        var count = Math.Min(Amount, upgradable.Count);
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.UpgradeSelectionPrompt, count);
        var selected = (await CardSelectCmd.FromHand(
            choiceContext,
            player,
            prefs,
            c => c.IsUpgradable,
            this)).ToList();

        if (selected.Count == 0)
            return;

        Flash();
        CardCmd.Upgrade(selected, CardPreviewStyle.None);
    }
}
