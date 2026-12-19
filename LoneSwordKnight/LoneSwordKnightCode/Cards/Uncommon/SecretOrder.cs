using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 密令：1C→0C，回合开始时，选择手牌中一张牌升级。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class SecretOrder : LoneSwordCardModel
{
    public SecretOrder() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithCostUpgradeBy(-1);
        WithPower<SecretOrderPower>(1, 0, false);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SecretOrderPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["SecretOrderPower"].IntValue,
            Owner.Creature,
            this);
    }
}
