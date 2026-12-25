using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 回旋往复：1C，连携，本回合每触发 1 次连携对全体造成 5→6 点伤害（多段、非攻击）。
/// 连携：本次每触发 1 张连携牌，对全体造成 3→4 点伤害（多段、非攻击）。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class BackAndForth : SpearGuardCardModel, ILinkedCard
{
    public BackAndForth() : base(1, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
    {
        WithKeywords(SpearGuardKeywords.Linked);
        WithVar("ActiveDamage", 5, 1);
        WithVar("LinkedDamage", 3, 1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var hits = SpearGuardModel.GetLinkedTriggerCountThisTurn(Owner);
        var dmg = DynamicVars["ActiveDamage"].IntValue;

        for (var i = 0; i < hits; i++)
        {
            if (CombatManager.Instance.IsOverOrEnding)
                break;

            var opponents = Owner.GetAllOpponents();
            if (opponents.Count == 0)
                break;

            await CreatureCmd.Damage(choiceContext, opponents, dmg, ValueProp.Unpowered, Owner.Creature);
        }
    }

    public async Task OnLinkedTrigger(
        PlayerChoiceContext choiceContext,
        Player player,
        CardModel triggerSource,
        int linkedCount)
    {
        var dmg = DynamicVars["LinkedDamage"].IntValue;

        for (var i = 0; i < linkedCount; i++)
        {
            if (CombatManager.Instance.IsOverOrEnding)
                break;

            var opponents = player.GetAllOpponents();
            if (opponents.Count == 0)
                break;

            await CreatureCmd.Damage(choiceContext, opponents, dmg, ValueProp.Unpowered, player.Creature);
        }
    }
}
