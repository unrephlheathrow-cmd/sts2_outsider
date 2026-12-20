using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 全力冲刺：2C，造成17→19点伤害，随后给予3层「对峙」。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class FullCharge : SpearGuardCardModel, IStandoffApplierCard
{
    public FullCharge() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithDamage(17, 2);
        WithPower<StandoffPower>(3, 0, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_heavy_blunt")
            .Execute(choiceContext);

        if (cardPlay.Target != null && cardPlay.Target.IsAlive)
        {
            await SpearGuardCmd.ApplyStandoff(
                choiceContext,
                cardPlay.Target,
                DynamicVars["StandoffPower"].IntValue,
                Owner.Creature,
                this);
        }
    }
}
