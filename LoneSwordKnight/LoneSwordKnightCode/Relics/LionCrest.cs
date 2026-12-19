using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Relics;

/// <summary>
/// 狮子纹章（初始遗物）：每场战斗开始时，进入正手姿态。
/// </summary>
[Pool(typeof(LoneSwordKnightRelicPool))]
public sealed class LionCrest : LoneSwordRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ForehandStancePower>()];

    public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<HereditaryInsignia>();

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner || player.PlayerCombatState is not { TurnNumber: 1 })
            return;

        Flash();
        await LoneSwordCmd.EnterStance(choiceContext, Owner, StanceType.Forehand);
    }
}
