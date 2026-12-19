using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 且战且退：1C，奇巧，防6→9，对所有被标记的敌人标记5。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class FightingRetreat : LoneSwordCardModel
{
    public FightingRetreat() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithKeywords(CardKeyword.Sly);
        WithBlock(6, 3);
        WithPower<MarkPower>(5, 0, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardBlock(this, cardPlay);

        var markedEnemies = Owner.GetAllOpponents()
            .Where(e => e.GetMarkAmount() > 0)
            .ToList();

        if (markedEnemies.Count > 0)
            await LoneSwordCmd.ApplyMark(choiceContext, markedEnemies, DynamicVars["MarkPower"].IntValue, Owner.Creature, this);
    }
}
