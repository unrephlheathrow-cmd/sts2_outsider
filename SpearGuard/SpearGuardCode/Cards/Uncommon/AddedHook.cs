using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 加装钩：2→1C，场上每有一名敌人，你的攻击额外造成 20% 伤害。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class AddedHook : SpearGuardCardModel
{
    public AddedHook() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithCostUpgradeBy(-1);
        WithVar("BonusPercent", 20);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<AddedHookPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["BonusPercent"].IntValue,
            Owner.Creature,
            this);
    }
}
