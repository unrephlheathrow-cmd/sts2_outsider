using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Patches;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 截剑强攻：2C，只能对意图为攻击的敌人施放。造成32→40点伤害，你获得1层易伤。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class InterceptAssault : LoneSwordCardModel, ICustomTargetFilterCard
{
    public InterceptAssault() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithDamage(32, 8);
        WithPower<VulnerablePower>(1, 0, true);
    }

    protected override bool IsPlayable =>
        Owner?.GetAllOpponents().Any(e => e.IntendsToAttack()) == true;

    protected override bool ShouldGlowGoldInternal => IsPlayable;

    public bool IsCustomValidTarget(Creature target) => target.IntendsToAttack();

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target == null || !IsCustomValidTarget(cardPlay.Target))
            return;

        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_heavy_blunt")
            .Execute(choiceContext);

        await PowerCmd.Apply<VulnerablePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["VulnerablePower"].IntValue,
            Owner.Creature,
            this);
    }
}
