using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Relics;

/// <summary>
/// 加固护手（普通）：进入侧手姿态时，获得 3 点格挡。
/// </summary>
[Pool(typeof(LoneSwordKnightRelicPool))]
public sealed class ReinforcedGuard : LoneSwordRelicModel, IOnStanceChanged
{
    public override RelicRarity Rarity => RelicRarity.Common;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<BackhandStancePower>(),
        HoverTipFactory.Static(StaticHoverTip.Block)
    ];

    public async Task OnStanceChanged(
        PlayerChoiceContext ctx,
        Player player,
        StanceType oldStance,
        StanceType newStance,
        CardModel? source)
    {
        if (player != Owner || newStance != StanceType.Backhand || oldStance == StanceType.Backhand)
            return;

        Flash();
        await CreatureCmd.GainBlock(Owner.Creature, 3m, ValueProp.Unpowered, null);
    }
}
