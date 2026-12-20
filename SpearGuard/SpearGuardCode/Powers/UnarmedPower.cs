using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Abstract;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 空手：你的下 {Amount} 张攻击牌的基础伤害修改为 5（随后正常叠加力量、易伤、对峙、虚弱等增减伤）。
/// 因为既可作为重击代价也能强化低基伤多段攻击，设为 Buff 以免被人工制品意外抵消。
/// </summary>
public sealed class UnarmedPower : SpearGuardPowerModel
{
    public const decimal OverrideBaseDamage = 5m;

    private CardModel? _skipCard;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public void MarkSkipCard(CardModel card)
    {
        _skipCard = card;
    }

    public void ClearSkipCard(CardModel card)
    {
        if (ReferenceEquals(_skipCard, card))
            _skipCard = null;
    }

    public bool ShouldSkip(CardModel card) =>
        _skipCard != null && ReferenceEquals(_skipCard, card);

    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();
        _skipCard = null;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner?.Creature != Owner)
            return;

        if (_skipCard != null && ReferenceEquals(_skipCard, cardPlay.Card))
        {
            _skipCard = null;
            return;
        }

        if (!cardPlay.IsLastInSeries)
            return;

        if (cardPlay.Card.Type != CardType.Attack)
            return;

        Flash();
        await PowerCmd.Decrement(this);
    }
}
