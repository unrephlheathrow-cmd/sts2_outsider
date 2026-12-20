using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 剑走偏锋：1C，触发标记，打9，标记10→14。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class UnorthodoxEdge : LoneSwordCardModel
{
    public UnorthodoxEdge() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithDamage(9);
        WithPower<MarkPower>(10, 4, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await LoneSwordCmd.TriggerMark(choiceContext, Owner, cardPlay.Target, 1, this);

        if (cardPlay.Target != null && (cardPlay.Target.IsAlive || LoneSwordCmd.IsExpandedToAllEnemies(Owner.Creature, this)))
        {
            await CommonActions.CardAttack(this, cardPlay)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }

        if (cardPlay.Target != null)
            await LoneSwordCmd.ApplyMark(choiceContext, cardPlay.Target, DynamicVars["MarkPower"].IntValue, Owner.Creature, this);
    }
}
