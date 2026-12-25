using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Cards;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 过劳：2C，敲后保留。在手牌中时你额外造成 50% 伤害，打出攻击牌时将 1 张晕眩加入弃牌堆。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Overwork : SpearGuardCardModel
{
    public Overwork() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        WithKeyword(CardKeyword.Retain, UpgradeType.Add);
        WithVar("BonusPercent", 50);
        WithTips(_ => [HoverTipFactory.FromCard<Dazed>()]);
    }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        return Task.CompletedTask;
    }
}
