using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 久经考验：1→0C，回合内未损失生命值时，下回合开始覆甲不降低。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class BattleTested : SpearGuardCardModel
{
    public BattleTested() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithCostUpgradeBy(-1);
        WithTips(_ => [HoverTipFactory.FromPower<PlatingPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<BattleTestedPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }
}
