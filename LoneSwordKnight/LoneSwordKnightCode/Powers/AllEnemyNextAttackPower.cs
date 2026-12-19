using LoneSwordKnight.Code.Abstract;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 举剑势：你的下 {Amount} 张攻击牌对所有敌人生效。
/// </summary>
public sealed class AllEnemyNextAttackPower : LoneSwordPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public CardModel? ActiveAttackCard { get; private set; }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner?.Creature != Owner || Amount <= 0)
            return Task.CompletedTask;

        if (cardPlay.Card.Type == CardType.Attack && ActiveAttackCard == null)
            ActiveAttackCard = cardPlay.Card;

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner?.Creature != Owner || !cardPlay.IsLastInSeries)
            return;

        if (!ReferenceEquals(ActiveAttackCard, cardPlay.Card))
            return;

        ActiveAttackCard = null;
        Flash();
        await PowerCmd.Decrement(this);
    }
}
