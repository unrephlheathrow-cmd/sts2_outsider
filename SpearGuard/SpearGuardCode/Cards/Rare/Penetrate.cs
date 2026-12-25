using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 穿透：1C，施加 1 层对峙，对所有「对峙」的敌人造成 15→18 点伤害。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Penetrate : SpearGuardCardModel, IStandoffApplierCard
{
    public Penetrate() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithPower<StandoffPower>(1, 0, true);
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

        var standoffTargets = Owner.GetStandoffOpponents();
        if (standoffTargets.Count > 0)
        {
            await CreatureCmd.Damage(
                choiceContext,
                standoffTargets,
                DynamicVars.Damage,
                Owner.Creature,
                this,
                cardPlay);
        }
    }
}
