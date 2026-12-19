using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 余威：0C，连携，造成6→8点伤害。连携：对随机敌人造成8点伤害（正常攻击伤害，吃力量/易伤/对峙/虚弱/空手）。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class LingeringMight : SpearGuardCardModel, ILinkedCard
{
    public LingeringMight() : base(0, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithKeywords(SpearGuardKeywords.Linked);
        WithDamage(6, 2);
        WithVar(new DamageVar("LinkedDamage", 8m, ValueProp.Move));
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    public async Task OnLinkedTrigger(
        PlayerChoiceContext choiceContext,
        Player player,
        CardModel triggerSource,
        int linkedCount)
    {
        var opponents = player.GetAllOpponents();
        if (opponents.Count == 0)
            return;

        var target = player.RunState.Rng.CombatTargets.NextItem(opponents);
        if (target == null)
            return;

        await CreatureCmd.Damage(
            choiceContext,
            target,
            DynamicVars["LinkedDamage"].BaseValue,
            ValueProp.Move,
            player.Creature,
            this,
            null);
    }
}
