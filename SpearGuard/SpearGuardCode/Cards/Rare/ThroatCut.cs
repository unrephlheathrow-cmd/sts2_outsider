using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 封喉：1C，造成 16→20 点伤害，减少 6 层计数。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class ThroatCut : SpearGuardCardModel
{
    public ThroatCut() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithDamage(16, 4);
        WithVar("CounterLoss", 6);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        SpearGuardModel.ModifyCrossTurnPlayCount(Owner, -DynamicVars["CounterLoss"].IntValue);
    }
}
