using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 下潜上刺：1C，保留，消耗，打10→13，对意图为攻击的目标施加1层虚弱、1层摧残。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class DuckingUppercut : LoneSwordCardModel
{
    public DuckingUppercut() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithKeywords(CardKeyword.Retain, CardKeyword.Exhaust);
        WithDamage(10, 3);
        WithPower<WeakPower>(1, 0, true);
        WithPower<DebilitatePower>(1, 0, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        var attackingTargets = LoneSwordCmd.ResolveAttackTargets(Owner, cardPlay.Target, this)
            .Where(t => t.IntendsToAttack())
            .ToList();

        if (attackingTargets.Count > 0)
        {
            await PowerCmd.Apply<WeakPower>(choiceContext, attackingTargets, DynamicVars["WeakPower"].IntValue, Owner.Creature, this);
            await PowerCmd.Apply<DebilitatePower>(choiceContext, attackingTargets, DynamicVars["DebilitatePower"].IntValue, Owner.Creature, this);
        }
    }
}
