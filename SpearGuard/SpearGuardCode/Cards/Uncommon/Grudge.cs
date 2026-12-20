using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 怨念：1→0C，每回合第一次对敌人施加负面效果时，给予目标 1 层对峙（群体负面优先给予意图攻击的敌人）。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Grudge : SpearGuardCardModel
{
    public Grudge() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithCostUpgradeBy(-1);
        WithVar("StandoffAmount", 1);
        WithTips(_ => [HoverTipFactory.FromPower<StandoffPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<GrudgePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["StandoffAmount"].IntValue,
            Owner.Creature,
            this);
    }
}
