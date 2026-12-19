using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Keywords;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 飞槊：2C，连携，对所有敌人造成15→18点伤害，获得1层「空手」，并将此牌置于抽牌堆顶。
/// 连携（最先触发）：清除「空手」。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class FlyingLance : SpearGuardCardModel, ILinkedCard
{
    public FlyingLance() : base(2, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
    {
        WithKeywords(SpearGuardKeywords.Linked);
        WithDamage(15, 3);
        WithPower<UnarmedPower>(1, 0, true);
    }

    public int LinkedPriority => 100;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_heavy_blunt")
            .Execute(choiceContext);

        await SpearGuardCmd.ApplyUnarmed(
            choiceContext,
            Owner.Creature,
            DynamicVars["UnarmedPower"].IntValue,
            this);
    }

    public override CardLocation ModifyCardPlayResultLocation(
        CardModel card,
        bool isAutoPlay,
        ResourceInfo resources,
        CardLocation cardLocation)
    {
        if (card == this && cardLocation.pileType is PileType.Discard or PileType.Draw)
            return new CardLocation(cardLocation.player, PileType.Draw, CardPilePosition.Top);

        return cardLocation;
    }

    public async Task OnLinkedTrigger(
        PlayerChoiceContext choiceContext,
        Player player,
        CardModel triggerSource,
        int linkedCount)
    {
        var unarmed = player.Creature.GetPower<UnarmedPower>();
        if (unarmed != null)
            await PowerCmd.Remove(unarmed);
    }
}
