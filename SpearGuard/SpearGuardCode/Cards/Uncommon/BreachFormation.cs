using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 陷阵：0C，连携，造成13→16点伤害，结束回合（先结算完本轮连携）。连携：失去2层覆甲（最低降到0）。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class BreachFormation : SpearGuardCardModel, ILinkedCard
{
    public BreachFormation() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithKeywords(SpearGuardKeywords.Linked);
        WithDamage(13, 3);
        WithPower<PlatingPower>(2, 0, true);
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
        var plating = player.Creature.GetPower<PlatingPower>();
        if (plating == null || plating.Amount <= 0)
            return;

        var loss = Math.Min(DynamicVars["PlatingPower"].IntValue, plating.Amount);
        if (loss >= plating.Amount)
            await PowerCmd.Remove(plating);
        else
            await PowerCmd.ModifyAmount(choiceContext, plating, -loss, player.Creature, this);
    }
}
