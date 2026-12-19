using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 投矛：1C，造成15→19点伤害，获得1层「空手」。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class ThrowSpear : SpearGuardCardModel
{
    public ThrowSpear() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithDamage(15, 4);
        WithPower<UnarmedPower>(1, 0, true);
    }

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
}
