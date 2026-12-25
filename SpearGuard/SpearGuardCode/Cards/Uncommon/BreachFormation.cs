using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 陷阵：0C，连携，造成13→16点伤害，结束回合（先结算完本轮连携）。连携：往抽牌堆随机加入1张「伤口」。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class BreachFormation : SpearGuardCardModel, ILinkedCard
{
    public BreachFormation() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithKeywords(SpearGuardKeywords.Linked);
        WithDamage(13, 3);
        WithTips(_ => [HoverTipFactory.FromCard<Wound>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_heavy_blunt")
            .Execute(choiceContext);

        SpearGuardModel.ScheduleEndTurnAfterPlay(Owner);
    }

    public async Task OnLinkedTrigger(
        PlayerChoiceContext choiceContext,
        Player player,
        CardModel triggerSource,
        int linkedCount)
    {
        if (CombatState == null)
            return;

        var wound = CombatState.CreateCard<Wound>(player);
        await CardPileCmd.AddGeneratedCardToCombat(wound, PileType.Draw, player, CardPilePosition.Random);
    }
}
