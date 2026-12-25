using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Cards;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Extensions;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 乱刺：X费，随机造成X次8→10点伤害，将1张「晕眩」加入弃牌堆。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class WildThrust : SpearGuardCardModel
{
    public WildThrust() : base(0, CardType.Attack, CardRarity.Common, TargetType.RandomEnemy)
    {
        WithDamage(8, 2);
        WithTips(_ => [HoverTipFactory.FromCard<Dazed>()]);
    }

    protected override bool HasEnergyCostX => true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState == null)
            return;

        var hits = ResolveEnergyXValue();
        for (var i = 0; i < hits; i++)
        {
            if (CombatManager.Instance.IsOverOrEnding || Owner.GetAllOpponents().Count == 0)
                break;

            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .TargetingRandomOpponents(CombatState, true)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }

        if (!CombatManager.Instance.IsOverOrEnding)
        {
            var dazed = CombatState.CreateCard<Dazed>(Owner);
            await CardPileCmd.AddGeneratedCardToCombat(dazed, PileType.Discard, Owner);
        }
    }
}
