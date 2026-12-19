using BaseLib.Abstracts;
using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 三尖放血：1C，触发标记时，抽2张牌，敲后固有。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class TriPointBleed : LoneSwordCardModel
{
    public TriPointBleed() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithKeyword(CardKeyword.Innate, UpgradeType.Add);
        WithPower<TriPointBleedPower>(2, 0, false);
        WithTips(_ => [HoverTipFactory.FromPower<MarkPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<TriPointBleedPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["TriPointBleedPower"].IntValue,
            Owner.Creature,
            this);
    }
}
