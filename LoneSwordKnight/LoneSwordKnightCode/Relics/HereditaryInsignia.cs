using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Relics;

/// <summary>
/// 世袭徽记（狮子纹章的欧洛巴斯之触升级版）：每场战斗开始时，进入双手姿态，并给予所有敌人 10 层标记。
/// </summary>
[Pool(typeof(LoneSwordKnightRelicPool))]
public sealed class HereditaryInsignia : LoneSwordRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<TwoHandedStancePower>(),
        HoverTipFactory.FromPower<MarkPower>()
    ];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner || player.PlayerCombatState is not { TurnNumber: 1 })
            return;

        Flash();
        await LoneSwordCmd.EnterStance(choiceContext, Owner, StanceType.TwoHanded);
        await LoneSwordCmd.ApplyMark(choiceContext, Owner.GetAllOpponents(), 10, Owner.Creature, null);
    }
}
