using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 藏拙：1C，回合结束时若本回合打出不超过 3→4 张牌，下回合开始时额外抽 2 张牌。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class ConcealStrength : SpearGuardCardModel
{
    public ConcealStrength() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithVar("PlayLimit", 3, 1);
        WithVar("ExtraDraw", 2);
        WithTips(_ => [HoverTipFactory.FromPower<DrawCardsNextTurnPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var drawAmount = DynamicVars["ExtraDraw"].IntValue;
        if (DynamicVars["PlayLimit"].IntValue <= ConcealStrengthPower.MaxPlays)
        {
            await PowerCmd.Apply<ConcealStrengthPower>(
                choiceContext,
                Owner.Creature,
                drawAmount,
                Owner.Creature,
                this);
        }
        else
        {
            await PowerCmd.Apply<ConcealStrengthPlusPower>(
                choiceContext,
                Owner.Creature,
                drawAmount,
                Owner.Creature,
                this);
        }
    }
}
