using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 威慑：1C，消耗，给予被标记敌人3→4层虚弱。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class Intimidate : LoneSwordCardModel
{
    public Intimidate() : base(1, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
    {
        WithKeywords(CardKeyword.Exhaust);
        WithPower<WeakPower>(3, 1, true);
        WithTips(_ => [HoverTipFactory.FromPower<MarkPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var markedEnemies = Owner.GetAllOpponents()
            .Where(e => e.GetMarkAmount() > 0)
            .ToList();

        if (markedEnemies.Count == 0)
            return;

        await PowerCmd.Apply<WeakPower>(choiceContext, markedEnemies, DynamicVars["WeakPower"].IntValue, Owner.Creature, this);
    }
}
