using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 截掌：1C，造成2点伤害4→5次。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class InterceptingPalm : SpearGuardCardModel
{
    public InterceptingPalm() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithDamage(2, 0);
        WithVar("HitCount", 4, 1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitCount(DynamicVars["HitCount"].IntValue)
            .WithHitFx("vfx/vfx_attack_blunt")
            .Execute(choiceContext);
    }
}
