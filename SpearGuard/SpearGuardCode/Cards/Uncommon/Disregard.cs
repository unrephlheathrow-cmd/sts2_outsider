using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 漠视：1C，获得5→7点格挡2次，取消所有意图为攻击的敌人的对峙。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Disregard : SpearGuardCardModel
{
    public Disregard() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithBlock(5, 2);
        WithTips(_ => [HoverTipFactory.FromPower<StandoffPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardBlock(this, cardPlay);
        await CommonActions.CardBlock(this, cardPlay);

        foreach (var enemy in Owner.GetAllOpponents())
        {
            if (SpearGuardModel.IsEnemyIntendingToAttack(enemy)
                && enemy.GetPower<StandoffPower>() is { } standoff)
            {
                await PowerCmd.Remove(standoff);
            }
        }
    }
}
