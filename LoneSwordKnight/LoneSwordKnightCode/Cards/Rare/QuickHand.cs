using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 快手：2C→1C，你的X费牌实际效果为X+1。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class QuickHand : LoneSwordCardModel
{
    public QuickHand() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithCostUpgradeBy(-1);
        WithPower<QuickHandPower>(1, 0, false);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<QuickHandPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["QuickHandPower"].IntValue,
            Owner.Creature,
            this);
    }
}
