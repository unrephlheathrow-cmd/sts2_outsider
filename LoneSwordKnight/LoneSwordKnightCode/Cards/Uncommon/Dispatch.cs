using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Keywords;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 调遣：2C→1C，接下来的3个回合（包括本回合）结束时给手中一张牌添加保留和寻回。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class Dispatch : LoneSwordCardModel
{
    public Dispatch() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithCostUpgradeBy(-1);
        WithPower<DispatchPower>(3, 0, false);
        WithTips(_ =>
        [
            HoverTipFactory.FromKeyword(CardKeyword.Retain),
            HoverTipFactory.FromKeyword(LoneSwordKeywords.Retrieve)
        ]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<DispatchPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["DispatchPower"].IntValue,
            Owner.Creature,
            this);
    }
}
