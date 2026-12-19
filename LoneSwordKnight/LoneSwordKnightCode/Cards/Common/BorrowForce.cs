using BaseLib.Abstracts;
using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Cards.Common;

/// <summary>
/// 借力：0C，给予2层虚弱，随后对目标以外的敌人造成相当于目标攻击数值的伤害。敲后带“寻回”（可以对不攻击的敌人使用→不造伤害）。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class BorrowForce : LoneSwordCardModel
{
    public BorrowForce() : base(0, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithPower<WeakPower>(2, 0, true);
        WithKeyword(LoneSwordKeywords.Retrieve, UpgradeType.Add);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target == null)
            return;

        await PowerCmd.Apply<WeakPower>(
            choiceContext,
            cardPlay.Target,
            DynamicVars["WeakPower"].IntValue,
            Owner.Creature,
            this);

        if (!cardPlay.Target.IntendsToAttack())
            return;

        var intentDamage = cardPlay.Target.GetIntentTotalAttackDamage(Owner);
        if (intentDamage <= 0)
            return;

        var otherEnemies = Owner.GetAllOpponents()
            .Where(e => e != cardPlay.Target)
            .ToList();

        if (otherEnemies.Count == 0)
            return;

        await CreatureCmd.Damage(
            choiceContext,
            otherEnemies,
            intentDamage,
            ValueProp.Unpowered,
            Owner.Creature,
            this,
            cardPlay);
    }
}
