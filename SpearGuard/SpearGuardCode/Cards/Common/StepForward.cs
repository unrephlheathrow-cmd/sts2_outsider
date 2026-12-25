using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 上前：2C，造成14→18点伤害，增加3→4层计数。寻回。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class StepForward : SpearGuardCardModel
{
    public StepForward() : base(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithKeywords(SpearGuardKeywords.Retrieve);
        WithDamage(14, 4);
        WithVar("CounterGain", 3, 1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        SpearGuardModel.ModifyCrossTurnPlayCount(Owner, DynamicVars["CounterGain"].IntValue);
    }
}
