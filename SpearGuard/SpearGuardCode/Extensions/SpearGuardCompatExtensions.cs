using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using SpearGuard.Code.Core;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Extensions;

/// <summary>
/// 面向外部 Mod（如愚者、故障机器人/机宝）的零硬依赖公开只读兼容接口。
/// </summary>
public static class SpearGuardCompatExtensions
{
    public static bool HasStandoff(this Creature? creature) =>
        creature != null && creature.IsAlive && creature.HasPower<StandoffPower>();

    public static int GetStandoffAmount(this Creature? creature) =>
        creature?.GetPower<StandoffPower>()?.Amount ?? 0;

    public static int GetCrossTurnPlayCount(this Player player) =>
        SpearGuardModel.GetCrossTurnPlayCount(player);

    public static int GetTurnPlayCount(this Player player) =>
        SpearGuardModel.GetTurnPlayCount(player);

    public static bool IsUnarmed(this Creature? creature) =>
        creature != null && (creature.GetPower<UnarmedPower>()?.Amount ?? 0) > 0;
}
