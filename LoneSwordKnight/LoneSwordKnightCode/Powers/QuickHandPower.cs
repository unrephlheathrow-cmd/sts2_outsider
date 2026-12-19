using LoneSwordKnight.Code.Abstract;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 快手：你的 X 费牌实际效果视为 X + {Amount}。
/// </summary>
public sealed class QuickHandPower : LoneSwordPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override int ModifyXValue(CardModel card, int originalValue)
    {
        if (card.Owner?.Creature != Owner || Amount <= 0)
            return originalValue;

        Flash();
        return originalValue + Amount;
    }
}
