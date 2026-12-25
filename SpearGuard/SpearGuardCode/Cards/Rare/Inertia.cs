using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Keywords;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 惯性：1C，回合首次打出连携牌时，每将触发 1 次效果先获得 2→3 点临时力量。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Inertia : SpearGuardCardModel
{
    public Inertia() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithVar("TempStrength", 2, 1);
        WithTips(_ => [HoverTipFactory.FromKeyword(SpearGuardKeywords.Linked), HoverTipFactory.FromPower<StrengthPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<InertiaPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["TempStrength"].IntValue,
            Owner.Creature,
            this);
    }
}
