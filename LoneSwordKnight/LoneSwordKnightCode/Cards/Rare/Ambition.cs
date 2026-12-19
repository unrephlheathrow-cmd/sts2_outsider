using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 野望：1C→0C，回合开始时从弃牌堆随机抽一张牌。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class Ambition : LoneSwordCardModel
{
    public Ambition() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithCostUpgradeBy(-1);
        WithPower<AmbitionPower>(1, 0, false);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<AmbitionPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["AmbitionPower"].IntValue,
            Owner.Creature,
            this);
    }
}
