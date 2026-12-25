using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 因势利导：0C，计数为 12→10 的倍数时，可免费打出手牌。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class GoWithMomentum : SpearGuardCardModel
{
    public GoWithMomentum() : base(0, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithVar("CounterDivisor", 12, -2);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!IsUpgraded)
            await PowerCmd.Apply<GoWithMomentumPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        else
            await PowerCmd.Apply<GoWithMomentumPlusPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }
}
