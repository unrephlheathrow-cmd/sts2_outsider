using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 寸长寸强：2C，造成22→26点伤害，每有3层覆甲额外造成25%伤害。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class ReachAdvantage : SpearGuardCardModel
{
    private const int PlatingStep = 3;
    private const decimal BonusPerStep = 0.25m;

    public ReachAdvantage() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithDamage(22, 4);
        WithVar("PlatingStep", PlatingStep);
        WithVar("BonusPercent", 25);
        WithTips(_ => [HoverTipFactory.FromPower<PlatingPower>()]);
    }

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (cardSource != this || !props.IsPoweredAttack() || Owner == null)
            return 1m;

        var steps = Owner.Creature.GetPowerAmount<PlatingPower>() / PlatingStep;
        return steps > 0 ? 1m + BonusPerStep * steps : 1m;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_heavy_blunt")
            .Execute(choiceContext);
    }
}
