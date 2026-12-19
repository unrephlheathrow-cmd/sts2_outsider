using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Extensions;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 回身一枪：1C，造成6→7点伤害，随后对随机敌人造成10→11点伤害（可命中同一目标/单怪）。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class TurnaroundThrust : SpearGuardCardModel
{
    public TurnaroundThrust() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithDamage(6, 1);
        WithVar(new DamageVar("SecondaryDamage", 10m, ValueProp.Move).WithUpgrade(1));
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        if (CombatState != null && Owner.GetAllOpponents().Count > 0)
        {
            await DamageCmd.Attack(DynamicVars["SecondaryDamage"].BaseValue)
                .FromCard(this, cardPlay)
                .TargetingRandomOpponents(CombatState, true)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }
    }
}
