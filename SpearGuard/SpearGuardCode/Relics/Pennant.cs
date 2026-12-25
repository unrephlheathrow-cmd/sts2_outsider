using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Relics;

/// <summary>
/// 锦旗（稀有）：战斗开始时，选择手中 1 张非连携牌添加「连携：抽 2 张牌」。
/// </summary>
[Pool(typeof(SpearGuardRelicPool))]
public sealed class Pennant : SpearGuardRelicModel
{
    public const int LinkedDrawAmount = 2;

    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(SpearGuardKeywords.Linked)];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner
            || player.PlayerCombatState is not { TurnNumber: 1 }
            || !Owner.Creature.IsAlive
            || CombatManager.Instance.IsOverOrEnding)
            return;

        if (!player.GetHand().Any(c => !c.Keywords.Contains(SpearGuardKeywords.Linked)))
            return;

        var prefs = new CardSelectorPrefs(
            new LocString("relics", "SPEARGUARD-PENNANT.selectionScreenPrompt"),
            1);
        var selected = (await CardSelectCmd.FromHand(
            choiceContext,
            player,
            prefs,
            c => !c.Keywords.Contains(SpearGuardKeywords.Linked),
            this)).FirstOrDefault();

        if (selected != null)
        {
            Flash();
            SpearGuardModel.GrantLinkedDraw(selected, LinkedDrawAmount);
        }
    }
}
