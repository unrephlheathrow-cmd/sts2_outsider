using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Keywords;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Rooms;

namespace LoneSwordKnight.Code.Relics;

/// <summary>
/// 金剑穗（稀有）：每场战斗第一张谨慎牌视为被动打出（不计入每回合谨慎次数）。
/// </summary>
[Pool(typeof(LoneSwordKnightRelicPool))]
public sealed class GoldSwordTassel : LoneSwordRelicModel
{
    private bool _usedThisCombat;

    public bool IsReadyThisCombat => !_usedThisCombat;

    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(LoneSwordKeywords.Cautious)];

    public override Task BeforeCombatStart()
    {
        _usedThisCombat = false;
        Status = RelicStatus.Active;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _usedThisCombat = false;
        Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }

    public bool TryConsumeForManualCautiousPlay()
    {
        if (_usedThisCombat)
            return false;

        _usedThisCombat = true;
        Status = RelicStatus.Normal;
        Flash();
        return true;
    }
}
