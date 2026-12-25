using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 前驱：1C，固有，抽2→3张牌，获得1层覆甲。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Vanguard : SpearGuardCardModel
{
    public Vanguard() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithKeywords(CardKeyword.Innate);
        WithVar("Cards", 2, 1);
        WithPower<PlatingPower>(1, 0, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, DynamicVars["Cards"].IntValue, Owner);
        await PowerCmd.Apply<PlatingPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["PlatingPower"].IntValue,
            Owner.Creature,
            this);
    }
}
