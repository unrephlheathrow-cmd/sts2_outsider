using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace SpearGuard.Code.Abstract;

/// <summary>
/// 带有「连携（LINKED）」词条的卡牌实现此接口，以定义被其他连携牌从手牌触发时的效果。
/// 触发时不自触发，且由 SpearGuardCmd 正常弃置（可触发奇巧）而不计入出牌计数。
/// </summary>
public interface ILinkedCard
{
    /// <summary>
    /// 连携触发优先级，数值越高越先触发（同优先级按锁定时的手牌从左到右顺序）。
    /// </summary>
    int LinkedPriority => 0;

    Task OnLinkedTrigger(
        PlayerChoiceContext choiceContext,
        Player player,
        CardModel triggerSource,
        int linkedCount);
}
