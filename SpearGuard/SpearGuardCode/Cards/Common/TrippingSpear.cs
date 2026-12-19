using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 绊枪：1C，造成9→11点伤害。若本回合内上一张打出的牌是攻击牌，施加1层易伤和1层虚弱。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class TrippingSpear : SpearGuardCardModel
{
    public TrippingSpear() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithDamage(9, 2);
        WithPower<VulnerablePower>(1, 0, true);
        WithPower<WeakPower>(1, 0, true);
    }

    protected override bool ShouldGlowGoldInternal =>
        Owner != null && IsInCombat && SpearGuardModel.WasPreviousCardTypeThisTurn(Owner, this, CardType.Attack);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var triggered = SpearGuardModel.WasPreviousCardTypeThisTurn(Owner, this, CardType.Attack);

        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        if (triggered && cardPlay.Target != null && cardPlay.Target.IsAlive)
        {
            await PowerCmd.Apply<VulnerablePower>(
                choiceContext,
                cardPlay.Target,
                DynamicVars["VulnerablePower"].IntValue,
                Owner.Creature,
                this);
            await PowerCmd.Apply<WeakPower>(
                choiceContext,
                cardPlay.Target,
                DynamicVars["WeakPower"].IntValue,
                Owner.Creature,
                this);
        }
    }
}
