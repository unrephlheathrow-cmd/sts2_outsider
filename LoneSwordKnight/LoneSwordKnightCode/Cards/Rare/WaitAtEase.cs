using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 以逸待劳：1C，消耗，对全体标记12→15，随后对标记值大于血量的敌人触发标记。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class WaitAtEase : LoneSwordCardModel
{
    public WaitAtEase() : base(1, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
    {
        WithKeywords(CardKeyword.Exhaust);
        WithPower<MarkPower>(12, 3, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var enemies = Owner.GetAllOpponents();
        if (enemies.Count == 0)
            return;

        await LoneSwordCmd.ApplyMark(choiceContext, enemies, DynamicVars["MarkPower"].IntValue, Owner.Creature, this);

        foreach (var enemy in Owner.GetAllOpponents())
        {
            if (enemy.IsAlive && enemy.GetMarkAmount() > enemy.CurrentHp)
                await LoneSwordCmd.TriggerMark(choiceContext, Owner, enemy, 1, this, allowAllEnemyExpansion: false);
        }
    }
}
