using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 钢铁形态：3C，获得 10 层覆甲。回合结束时敌人平分（敲后各受到）等于你格挡值的伤害。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class SteelForm : SpearGuardCardModel
{
    public SteelForm() : base(3, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithPower<PlatingPower>(10, 0, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<PlatingPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["PlatingPower"].IntValue,
            Owner.Creature,
            this);

        if (!IsUpgraded)
            await PowerCmd.Apply<SteelFormPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        else
            await PowerCmd.Apply<SteelFormPlusPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }
}
