using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Core;
using LoneSwordKnight.Code.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 高位架势：下 {Amount} 张牌将被额外打出一次，且无视谨慎限制。
/// </summary>
public sealed class HighStancePower : LoneSwordPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(LoneSwordKeywords.Cautious)];

    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
    {
        if (card.Owner?.Creature != Owner || Amount <= 0)
            return playCount;

        if (Owner.Player is { } player)
            LoneSwordModel.MarkHighStanceBypass(player, card);

        return playCount + 1;
    }

    public override async Task AfterModifyingCardPlayCount(CardModel card)
    {
        if (card.Owner?.Creature != Owner || Amount <= 0)
            return;

        Flash();
        await PowerCmd.Decrement(this);
    }
}
