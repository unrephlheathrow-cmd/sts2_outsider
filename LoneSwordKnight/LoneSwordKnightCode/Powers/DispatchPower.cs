using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Keywords;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 调遣：接下来 {Amount} 个回合结束时，选择手牌中的一张牌，为其添加保留和寻回。
/// </summary>
public sealed class DispatchPower : LoneSwordPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CardKeyword.Retain),
        HoverTipFactory.FromKeyword(LoneSwordKeywords.Retrieve)
    ];

    public override async Task BeforeSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !participants.Contains(Owner) || Owner.Player is not { } player || Amount <= 0)
            return;

        var eligible = player.GetHand()
            .Where(c => !c.Keywords.Contains(CardKeyword.Retain) || !c.Keywords.Contains(LoneSwordKeywords.Retrieve))
            .ToList();

        if (eligible.Count > 0)
        {
            var prompt = new LocString("powers", "LONESWORDKNIGHT-DISPATCH_POWER.selectionScreenPrompt");
            var prefs = new CardSelectorPrefs(prompt, 1);
            var selected = (await CardSelectCmd.FromHand(
                choiceContext,
                player,
                prefs,
                c => !c.Keywords.Contains(CardKeyword.Retain) || !c.Keywords.Contains(LoneSwordKeywords.Retrieve),
                this)).ToList();

            if (selected.Count > 0)
            {
                Flash();
                foreach (var card in selected)
                {
                    if (!card.Keywords.Contains(CardKeyword.Retain))
                        card.AddKeyword(CardKeyword.Retain);
                    if (!card.Keywords.Contains(LoneSwordKeywords.Retrieve))
                        card.AddKeyword(LoneSwordKeywords.Retrieve);
                }
            }
        }

        await PowerCmd.Decrement(this);
    }
}
