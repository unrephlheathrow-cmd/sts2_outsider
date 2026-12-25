using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 反制：1C，获得2层覆甲和3→4层荆棘。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Countermeasure : SpearGuardCardModel
{
    public Countermeasure() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithPower<PlatingPower>(2, 0, true);
        WithPower<ThornsPower>(3, 1, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<PlatingPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["PlatingPower"].IntValue,
            Owner.Creature,
            this);

        await PowerCmd.Apply<ThornsPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["ThornsPower"].IntValue,
            Owner.Creature,
            this);
    }
}
