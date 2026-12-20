using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 迅捷飞矛：0C，造成7→10点伤害，获得1层「空手」。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class SwiftJavelin : SpearGuardCardModel
{
    public SwiftJavelin() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithDamage(7, 3);
        WithPower<UnarmedPower>(1, 0, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        await SpearGuardCmd.ApplyUnarmed(
            choiceContext,
            Owner.Creature,
            DynamicVars["UnarmedPower"].IntValue,
            this);
    }
}
