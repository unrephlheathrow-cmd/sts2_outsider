using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Keywords;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 伤痕打击：1C，谨慎，打9→12，随后对目标造成等于其标记数值的伤害（不清除标记）。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class ScarStrike : LoneSwordCardModel
{
    public ScarStrike() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithKeywords(LoneSwordKeywords.Cautious);
        WithTags(CardTag.Strike);
        WithDamage(9, 3);
        WithTips(_ => [HoverTipFactory.FromPower<MarkPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        foreach (var target in LoneSwordCmd.ResolveAttackTargets(Owner, cardPlay.Target, this))
        {
            var markAmount = target.GetMarkAmount();
            if (markAmount > 0)
            {
                await CreatureCmd.Damage(
                    choiceContext,
                    target,
                    markAmount,
                    ValueProp.Unpowered,
                    Owner.Creature,
                    this,
                    cardPlay);
            }
        }
    }
}
