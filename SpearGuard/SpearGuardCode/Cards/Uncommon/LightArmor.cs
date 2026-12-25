using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 轻装：0C，减少4→3层计数并失去1层覆甲（不足则不生效），本回合你的攻击伤害增加50%。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class LightArmor : SpearGuardCardModel
{
    public LightArmor() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithVar("CounterCost", 4, -1);
        WithVar("PlatingCost", 1);
        WithVar("DamageBonus", 50);
        WithTips(_ => [HoverTipFactory.FromPower<PlatingPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var counterCost = DynamicVars["CounterCost"].IntValue;
        var platingCost = DynamicVars["PlatingCost"].IntValue;
        var counterBefore = SpearGuardModel.GetCrossTurnPlayCountBeforeCard(Owner, this);
        var plating = Owner.Creature.GetPower<PlatingPower>();

        if (counterBefore < counterCost || plating == null || plating.Amount < platingCost)
            return;

        SpearGuardModel.ModifyCrossTurnPlayCount(Owner, -counterCost);

        if (plating.Amount <= platingCost)
            await PowerCmd.Remove(plating);
        else
            await PowerCmd.ModifyAmount(choiceContext, plating, -platingCost, Owner.Creature, this);

        await PowerCmd.Apply<LightArmorPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["DamageBonus"].IntValue,
            Owner.Creature,
            this);
    }
}
