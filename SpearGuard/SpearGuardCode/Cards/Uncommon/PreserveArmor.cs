using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 惜物：2C，获得 6→7 层覆甲，覆甲上限提高 3→5 点（基础上限 15，单张增至 18→20）。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class PreserveArmor : SpearGuardCardModel
{
    public PreserveArmor() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithPower<PlatingPower>(6, 1, true);
        WithVar("PlatingCapBonus", 3, 2);
        WithVar("NewPlatingCap", 18, 2);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<PreserveArmorPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["PlatingCapBonus"].IntValue,
            Owner.Creature,
            this);

        await PowerCmd.Apply<PlatingPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["PlatingPower"].IntValue,
            Owner.Creature,
            this);
    }
}
