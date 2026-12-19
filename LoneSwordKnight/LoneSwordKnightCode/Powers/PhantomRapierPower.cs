using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Keywords;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 幽冥绣剑：「谨慎」词条不再限制你；带有「谨慎」的手牌获得保留。
/// </summary>
public sealed class PhantomRapierPower : LoneSwordPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(LoneSwordKeywords.Cautious),
        HoverTipFactory.FromKeyword(CardKeyword.Retain)
    ];

    public override Task BeforeFlush(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner)
            return Task.CompletedTask;

        foreach (var card in player.GetHand())
        {
            if (card.Keywords.Contains(LoneSwordKeywords.Cautious))
                card.GiveSingleTurnRetain();
        }

        return Task.CompletedTask;
    }
}
