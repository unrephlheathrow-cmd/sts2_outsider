using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Ancient;

/// <summary>
/// 冲阵（先古卡牌，古老牙齿变化自「长矛突刺」）：0C，给予 3→4 层对峙，造成 15→18 点伤害。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class ChargeFormation : SpearGuardCardModel, IStandoffApplierCard
{
    public ChargeFormation() : base(0, CardType.Attack, CardRarity.Ancient, TargetType.AnyEnemy)
    {
        WithPower<StandoffPower>(3, 1, true);
        WithDamage(15, 3);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is { IsAlive: true } target)
        {
            await SpearGuardCmd.ApplyStandoff(
                choiceContext,
                target,
                DynamicVars["StandoffPower"].IntValue,
                Owner.Creature,
                this);
        }

        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_heavy_blunt")
            .Execute(choiceContext);
    }
}
