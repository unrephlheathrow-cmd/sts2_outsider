using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 侧闪反刺：2C，奇巧，打12→15，随后对所有意图为攻击的敌人施加2层易伤，1层摧残。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class SidestepRiposte : LoneSwordCardModel
{
    public SidestepRiposte() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithKeywords(CardKeyword.Sly);
        WithDamage(12, 3);
        WithPower<VulnerablePower>(2, 0, true);
        WithPower<DebilitatePower>(1, 0, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        var attackingEnemies = Owner.GetAllOpponents()
            .Where(e => e.IntendsToAttack())
            .ToList();

        if (attackingEnemies.Count == 0)
            return;

        await PowerCmd.Apply<VulnerablePower>(choiceContext, attackingEnemies, DynamicVars["VulnerablePower"].IntValue, Owner.Creature, this);
        await PowerCmd.Apply<DebilitatePower>(choiceContext, attackingEnemies, DynamicVars["DebilitatePower"].IntValue, Owner.Creature, this);
    }
}
