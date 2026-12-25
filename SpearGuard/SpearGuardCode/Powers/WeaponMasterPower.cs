using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Extensions;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 武器大师：回合开始时，选择手中 1 张攻击牌，将其复制品洗入抽牌堆。
/// </summary>
public sealed class WeaponMasterPower : SpearGuardPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner || !Owner.IsAlive || CombatManager.Instance.IsOverOrEnding || Amount <= 0)
            return;

        for (var i = 0; i < Amount; i++)
        {
            if (!player.GetHand().Any(c => c.Type == CardType.Attack))
                break;

            var prefs = new CardSelectorPrefs(
                new LocString("powers", "SPEARGUARD-WEAPON_MASTER_POWER.selectionScreenPrompt"),
                1);
            var selected = (await CardSelectCmd.FromHand(
                choiceContext,
                player,
                prefs,
                c => c.Type == CardType.Attack,
                this)).FirstOrDefault();

            if (selected != null)
            {
                Flash();
                var clone = selected.CreateClone();
                await CardPileCmd.AddGeneratedCardToCombat(clone, PileType.Draw, player, CardPilePosition.Random);
            }
        }
    }
}
