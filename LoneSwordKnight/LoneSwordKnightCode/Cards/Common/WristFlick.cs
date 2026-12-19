using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Cards.Common;

/// <summary>
/// 翻腕：1C，打9→12，触发标记，给予1层虚弱。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class WristFlick : LoneSwordCardModel
{
    public WristFlick() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithDamage(9, 3);
        WithPower<WeakPower>(1, 0, true);
        WithTips(_ => [HoverTipFactory.FromPower<MarkPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        await LoneSwordCmd.TriggerMark(choiceContext, Owner, cardPlay.Target, 1, this);

        var targets = LoneSwordCmd.ResolveAttackTargets(Owner, cardPlay.Target, this);
        if (targets.Count > 0)
            await PowerCmd.Apply<WeakPower>(choiceContext, targets, DynamicVars["WeakPower"].IntValue, Owner.Creature, this);
    }
}
