using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Ancient;

/// <summary>
/// 神奇肩甲（先古卡牌，尘封魔典）：2C 能力，敲后固有、保留。打出与上一张类型不同的牌时（跨回合记忆），抽 1 张牌。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class MiraculousPauldrons : SpearGuardCardModel
{
    public MiraculousPauldrons() : base(2, CardType.Power, CardRarity.Ancient, TargetType.Self)
    {
        WithKeyword(CardKeyword.Innate, UpgradeType.Add);
        WithKeyword(CardKeyword.Retain, UpgradeType.Add);
        WithCards(1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var amount = DynamicVars.Cards.IntValue;
        var power = await PowerCmd.Apply<MiraculousPauldronsPower>(
            choiceContext,
            Owner.Creature,
            amount,
            Owner.Creature,
            this);
        power?.MarkSkipForCurrentPlay(this, amount);
    }
}
