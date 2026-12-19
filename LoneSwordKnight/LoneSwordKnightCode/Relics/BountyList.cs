using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;

namespace LoneSwordKnight.Code.Relics;

/// <summary>
/// 悬赏录（稀有）：每场战斗你首次施加标记时，对目标额外施加 2 层易伤、2 层虚弱。
/// </summary>
[Pool(typeof(LoneSwordKnightRelicPool))]
public sealed class BountyList : LoneSwordRelicModel, IOnMarkApplied
{
    private bool _triggeredThisCombat;
    private int _triggeredBatchId = -1;

    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<MarkPower>(),
        HoverTipFactory.FromPower<VulnerablePower>(),
        HoverTipFactory.FromPower<WeakPower>()
    ];

    public override Task BeforeCombatStart()
    {
        _triggeredThisCombat = false;
        _triggeredBatchId = -1;
        Status = RelicStatus.Active;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _triggeredThisCombat = false;
        _triggeredBatchId = -1;
        Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }

    public async Task OnMarkApplied(
        PlayerChoiceContext ctx,
        Player player,
        Creature target,
        int amount,
        CardModel? source)
    {
        if (player != Owner || !target.IsAlive || amount <= 0)
            return;

        var batchId = LoneSwordCmd.CurrentMarkApplyBatchId;
        if (_triggeredThisCombat && _triggeredBatchId != batchId)
            return;

        if (!_triggeredThisCombat)
        {
            _triggeredThisCombat = true;
            _triggeredBatchId = batchId;
            Status = RelicStatus.Normal;
            Flash();
        }

        await PowerCmd.Apply<VulnerablePower>(ctx, target, 2m, Owner.Creature, null);
        await PowerCmd.Apply<WeakPower>(ctx, target, 2m, Owner.Creature, null);
    }
}
