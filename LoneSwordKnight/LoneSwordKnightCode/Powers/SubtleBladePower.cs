using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 精微剑：打出带有谨慎的牌时，获得等同于当前手牌数 {Amount}% 的格挡（每次叠加 +100%）。
/// </summary>
public sealed class SubtleBladePower : LoneSwordPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(LoneSwordKeywords.Cautious),
        HoverTipFactory.Static(StaticHoverTip.Block)
    ];

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner?.Creature != Owner || Owner.Player == null || Amount <= 0)
            return;

        if (!cardPlay.Card.Keywords.Contains(LoneSwordKeywords.Cautious))
            return;

        var handCount = Owner.Player.GetHand().Count;
        var block = (int)Math.Floor(handCount * Amount / 100m);
        if (block <= 0)
            return;

        Flash();
        await CreatureCmd.GainBlock(Owner, block, ValueProp.Unpowered, null);
    }
}
