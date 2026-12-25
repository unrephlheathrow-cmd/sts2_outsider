using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 神奇肩甲：打出与上一张类型不同的牌时（跨回合记忆），抽 {Amount} 张牌。
/// </summary>
public sealed class MiraculousPauldronsPower : SpearGuardPowerModel
{
    private CardModel? _skipCard;
    private int _skipAmount;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();
        _skipCard = null;
        _skipAmount = 0;
    }

    public void MarkSkipForCurrentPlay(CardModel sourceCard, int addedStacks)
    {
        _skipCard = sourceCard;
        _skipAmount += addedStacks;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!cardPlay.IsLastInSeries
            || cardPlay.Card.Owner?.Creature != Owner
            || !Owner.IsAlive
            || CombatManager.Instance.IsOverOrEnding
            || Amount <= 0
            || Owner.Player is not { } player)
            return;

        var effectiveAmount = Amount;
        if (ReferenceEquals(cardPlay.Card, _skipCard))
        {
            effectiveAmount -= _skipAmount;
            _skipCard = null;
            _skipAmount = 0;
        }

        if (effectiveAmount <= 0)
            return;

        var prevType = SpearGuardModel.GetPreviousCardTypeInCombatBeforeCard(player, cardPlay.Card);
        if (prevType.HasValue && prevType.Value != cardPlay.Card.Type)
        {
            Flash();
            await CardPileCmd.Draw(choiceContext, effectiveAmount, player);
        }
    }
}
