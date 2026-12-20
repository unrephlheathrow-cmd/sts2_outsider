using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 有备无患：回合结束时，手中每有一种词条，获得 {Amount} 点格挡。
/// </summary>
public sealed class WellPreparedPower : LoneSwordPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.Static(StaticHoverTip.Block)];

    public override async Task BeforeFlush(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner || Amount <= 0)
            return;

        var distinctKeywords = player.GetHand()
            .SelectMany(c => c.Keywords)
            .Select(LoneSwordKeywords.NormalizeForDistinctCount)
            .Distinct()
            .Count();

        if (distinctKeywords <= 0)
            return;

        Flash();
        await CreatureCmd.GainBlock(Owner, distinctKeywords * Amount, ValueProp.Unpowered, null);
    }
}
