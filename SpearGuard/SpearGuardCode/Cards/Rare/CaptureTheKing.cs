using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Extensions;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 擒王：2C，造成 20→25 点伤害。击杀时，对总血量（最大生命值）最高的敌人再造成 15→18 点伤害。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class CaptureTheKing : SpearGuardCardModel
{
    public CaptureTheKing() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithDamage(20, 5);
        WithVar(new DamageVar("SecondaryDamage", 15m, ValueProp.Move).WithUpgrade(3));
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var attack = await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_heavy_blunt")
            .Execute(choiceContext);

        if (!attack.Results.SelectMany(r => r).Any(r => r.WasTargetKilled) || CombatManager.Instance.IsOverOrEnding)
            return;

        var opponents = Owner.GetAllOpponents();
        if (opponents.Count == 0)
            return;

        var maxHp = opponents.Max(e => e.MaxHp);
        var highest = opponents.Where(e => e.MaxHp == maxHp).ToList();
        var secondTarget = Owner.RunState.Rng.CombatTargets.NextItem(highest) ?? highest[0];

        await DamageCmd.Attack(DynamicVars["SecondaryDamage"].BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(secondTarget)
            .WithHitFx("vfx/vfx_heavy_blunt")
            .Execute(choiceContext);
    }
}
