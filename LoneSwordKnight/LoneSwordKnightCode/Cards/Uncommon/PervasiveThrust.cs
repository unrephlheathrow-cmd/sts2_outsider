using BaseLib.Abstracts;
using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Keywords;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 无孔不入：0C，造成相当于目标敌人格挡值60%的伤害，寻回，敲后保留。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class PervasiveThrust : LoneSwordCardModel
{
    public PervasiveThrust() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithKeywords(LoneSwordKeywords.Retrieve);
        WithKeyword(CardKeyword.Retain, UpgradeType.Add);
        WithVar("BlockPercent", 60);
        WithCalculatedDamage(
            0,
            (card, target) => Math.Floor((target?.Block ?? 0) * card.DynamicVars["BlockPercent"].BaseValue / 100m),
            ValueProp.Move);
        WithTips(_ => [HoverTipFactory.Static(StaticHoverTip.Block)]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (LoneSwordCmd.IsExpandedToAllEnemies(Owner.Creature, this))
        {
            using (LoneSwordCmd.SuppressAllEnemyExpansion())
            {
                foreach (var enemy in Owner.GetAllOpponents())
                {
                    if (!enemy.IsAlive || CombatManager.Instance.IsOverOrEnding)
                        continue;

                    await CommonActions.CardAttack(this, cardPlay, enemy, DynamicVars.CalculatedDamage)
                        .WithHitFx("vfx/vfx_attack_slash")
                        .Execute(choiceContext);
                }
            }

            return;
        }

        await CommonActions.CardAttack(this, cardPlay, cardPlay.Target, DynamicVars.CalculatedDamage)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
}
