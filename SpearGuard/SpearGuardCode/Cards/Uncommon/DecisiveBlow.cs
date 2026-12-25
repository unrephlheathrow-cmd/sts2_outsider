using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 一锤定音：2C（敲后保留），打出前计数器为5的倍数时，攻击牌伤害增加50%。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class DecisiveBlow : SpearGuardCardModel
{
    public DecisiveBlow() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithKeyword(CardKeyword.Retain, UpgradeType.Add);
        WithVar("CounterDivisor", 5);
        WithVar("DamageBonus", 50);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<DecisiveBlowPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["DamageBonus"].IntValue,
            Owner.Creature,
            this);
    }
}
