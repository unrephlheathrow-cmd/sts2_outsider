using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace LoneSwordKnight.Code.Cards.Common;

/// <summary>
/// 察觉：0C，对所有意图为攻击的敌人，标记9→13。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class KeenSense : LoneSwordCardModel
{
    public KeenSense() : base(0, CardType.Skill, CardRarity.Common, TargetType.AllEnemies)
    {
        WithPower<MarkPower>(9, 4, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var attackingEnemies = Owner.GetAllOpponents()
            .Where(e => e.IntendsToAttack())
            .ToList();

        if (attackingEnemies.Count == 0)
            return;

        await LoneSwordCmd.ApplyMark(choiceContext, attackingEnemies, DynamicVars["MarkPower"].IntValue, Owner.Creature, this);
    }
}
