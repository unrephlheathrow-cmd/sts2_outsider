using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 枪杆横扫：2C，对所有敌人造成11→14点伤害，你的下一张施加「对峙」的牌耗能减1。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class ShaftSweep : SpearGuardCardModel
{
    public ShaftSweep() : base(2, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
    {
        WithDamage(11, 3);
        WithPower<StandoffDiscountPower>(1, 0, true);
        WithTips(_ => [HoverTipFactory.FromPower<StandoffPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        await PowerCmd.Apply<StandoffDiscountPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["StandoffDiscountPower"].IntValue,
            Owner.Creature,
            this);
    }
}
