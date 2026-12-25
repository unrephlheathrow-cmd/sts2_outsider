using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Keywords;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 公会之友：1C，固有。回合开始时，从 2 张连携牌中选择 1 张加入手牌（敲后：其获得奇巧）。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class FriendOfTheGuild : SpearGuardCardModel
{
    public FriendOfTheGuild() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithKeywords(CardKeyword.Innate);
        WithVar("Choices", 2);
        WithTips(_ => IsUpgraded
            ? [HoverTipFactory.FromKeyword(SpearGuardKeywords.Linked), HoverTipFactory.FromKeyword(CardKeyword.Sly)]
            : [HoverTipFactory.FromKeyword(SpearGuardKeywords.Linked)]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!IsUpgraded)
            await PowerCmd.Apply<FriendOfTheGuildPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        else
            await PowerCmd.Apply<FriendOfTheGuildPlusPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }
}
