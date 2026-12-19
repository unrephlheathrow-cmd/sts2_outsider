using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 横扫：1C，对全体造成12→15点伤害，敌人每有10点标记，额外受8→10点伤害。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class WideSweep : LoneSwordCardModel
{
    public WideSweep() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
    {
        WithDamage(12, 3);
        WithVar("MarkStep", 10);
        WithVar("BonusDamage", 8, 2);
        WithTips(_ => [HoverTipFactory.FromPower<MarkPower>()]);
    }

    public override decimal ModifyDamageAdditive(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (cardSource != this || !props.IsPoweredAttack() || target == null)
            return 0m;

        var step = DynamicVars["MarkStep"].IntValue;
        if (step <= 0)
            return 0m;

        var stacks = target.GetMarkAmount() / step;
        return stacks * DynamicVars["BonusDamage"].BaseValue;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
}
