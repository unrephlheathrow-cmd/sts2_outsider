using BaseLib.Utils;
using LoneSwordKnight.Code.Character;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace LoneSwordKnight.Code.Relics;

/// <summary>
/// 古沉香（罕见，香料）：每 3 场战斗，将一张亡灵契约师的能力牌加入奖励。
/// </summary>
[Pool(typeof(LoneSwordKnightRelicPool))]
public sealed class AncientAgarwood : SpiceRelicBase
{
    protected override CardPoolModel TargetCardPool => ModelDb.CardPool<NecrobinderCardPool>();
}
