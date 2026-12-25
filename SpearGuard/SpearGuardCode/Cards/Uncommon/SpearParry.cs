using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 横矛招架：1C，施加2→3层虚弱；之后若目标意图攻击且打出前计数器大于其总伤害，施加1层摧残。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class SpearParry : SpearGuardCardModel
{
    public SpearParry() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithPower<WeakPower>(2, 1, true);
        WithPower<DebilitatePower>(1, 0, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        if (target == null || !target.IsAlive)
            return;

        await PowerCmd.Apply<WeakPower>(
            choiceContext,
            target,
            DynamicVars["WeakPower"].IntValue,
            Owner.Creature,
            this);

        if (!target.IsAlive)
            return;

        var attackIntents = target.Monster?.NextMove?.Intents.OfType<AttackIntent>().ToList();
        if (attackIntents is not { Count: > 0 })
            return;

        var totalDamage = attackIntents.Sum(i => i.GetTotalDamage([Owner.Creature], target));
        if (SpearGuardModel.GetCrossTurnPlayCountBeforeCard(Owner, this) > totalDamage)
        {
            await PowerCmd.Apply<DebilitatePower>(
                choiceContext,
                target,
                DynamicVars["DebilitatePower"].IntValue,
                Owner.Creature,
                this);
        }
    }
}
