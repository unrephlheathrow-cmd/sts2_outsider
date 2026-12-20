using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 乱刺：1C，随机造成2次6→8点伤害，优先攻击对峙目标。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class WildThrust : SpearGuardCardModel
{
    public WildThrust() : base(1, CardType.Attack, CardRarity.Common, TargetType.RandomEnemy)
    {
        WithDamage(6, 2);
        WithTips(_ => [HoverTipFactory.FromPower<StandoffPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState == null)
            return;

        for (var i = 0; i < 2; i++)
        {
            if (CombatManager.Instance.IsOverOrEnding)
                break;

            var standoffEnemies = Owner.GetStandoffOpponents();
            if (standoffEnemies.Count > 0)
            {
                var target = Owner.RunState.Rng.CombatTargets.NextItem(standoffEnemies);
                if (target != null)
                {
                    await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                        .FromCard(this, cardPlay)
                        .Targeting(target)
                        .WithHitFx("vfx/vfx_attack_slash")
                        .Execute(choiceContext);
                }
            }
            else if (Owner.GetAllOpponents().Count > 0)
            {
                await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                    .FromCard(this, cardPlay)
                    .TargetingRandomOpponents(CombatState, true)
                    .WithHitFx("vfx/vfx_attack_slash")
                    .Execute(choiceContext);
            }
            else
            {
                break;
            }
        }
    }
}
