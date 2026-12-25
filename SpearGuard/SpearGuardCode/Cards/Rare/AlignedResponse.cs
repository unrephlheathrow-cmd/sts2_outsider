using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 响应对齐：2→1C，每当你对敌人施加对峙时，抽 2 张牌。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class AlignedResponse : SpearGuardCardModel
{
    public AlignedResponse() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithCostUpgradeBy(-1);
        WithVar("Cards", 2);
        WithTips(_ => [HoverTipFactory.FromPower<StandoffPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<AlignedResponsePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["Cards"].IntValue,
            Owner.Creature,
            this);
    }
}
