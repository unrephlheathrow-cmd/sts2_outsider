using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 肉搏：1C，本回合内失去 10 点力量，造成 1 点伤害 8→10 次。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class CloseCombat : SpearGuardCardModel
{
    public CloseCombat() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithVar("StrengthLoss", 10);
        WithDamage(1, 0);
        WithVar("HitCount", 8, 2);
        WithTips(_ => [HoverTipFactory.FromPower<StrengthPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<DarkShacklesPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["StrengthLoss"].IntValue,
            Owner.Creature,
            this);

        await CommonActions.CardAttack(this, cardPlay)
            .WithHitCount(DynamicVars["HitCount"].IntValue)
            .WithHitFx("vfx/vfx_attack_blunt")
            .Execute(choiceContext);
    }
}
