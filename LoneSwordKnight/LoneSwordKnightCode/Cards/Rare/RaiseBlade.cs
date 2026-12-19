using BaseLib.Abstracts;
using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 举剑：1C，消耗（敲后取消消耗），侧手时：进入双手；正手时：下张攻击牌对所有敌人生效。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class RaiseBlade : LoneSwordCardModel
{
    public RaiseBlade() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        WithKeywords(CardKeyword.Exhaust);
        WithKeyword(CardKeyword.Exhaust, UpgradeType.Remove);
        WithTips(_ =>
        [
            HoverTipFactory.FromPower<BackhandStancePower>(),
            HoverTipFactory.FromPower<TwoHandedStancePower>(),
            HoverTipFactory.FromPower<ForehandStancePower>()
        ]);
    }

    protected override bool ShouldGlowGoldInternal =>
        Owner?.Creature.GetCurrentStance() is StanceType.Forehand or StanceType.Backhand;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var stance = Owner.Creature.GetCurrentStance();
        if (stance == StanceType.Backhand)
        {
            await LoneSwordCmd.EnterStance(choiceContext, Owner, StanceType.TwoHanded, this, cardPlay.PlayIndex);
        }
        else if (stance == StanceType.Forehand)
        {
            await PowerCmd.Apply<AllEnemyNextAttackPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        }
    }
}
