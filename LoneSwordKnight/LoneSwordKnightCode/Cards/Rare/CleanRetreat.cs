using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Keywords;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 全身而退：X费，奇巧，谨慎，获得7→9点格挡X次。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class CleanRetreat : LoneSwordCardModel
{
    public CleanRetreat() : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        WithKeywords(CardKeyword.Sly, LoneSwordKeywords.Cautious);
        WithBlock(7, 2);
    }

    protected override bool HasEnergyCostX => true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var times = ResolveEnergyXValue();
        for (var i = 0; i < times; i++)
            await CommonActions.CardBlock(this, cardPlay);
    }
}
