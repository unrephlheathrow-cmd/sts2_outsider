using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 诱敌：1C，连携，给予目标2→3层易伤。连携：随机选择1名敌人，一次性给予等同于本次被连携触发牌数（不含主动打出牌）的易伤。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class LureFoe : SpearGuardCardModel, ILinkedCard
{
    public LureFoe() : base(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithKeywords(SpearGuardKeywords.Linked);
        WithPower<VulnerablePower>(2, 1, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target != null && cardPlay.Target.IsAlive)
        {
            await PowerCmd.Apply<VulnerablePower>(
                choiceContext,
                cardPlay.Target,
                DynamicVars["VulnerablePower"].IntValue,
                Owner.Creature,
                this);
        }
    }

    public async Task OnLinkedTrigger(
        PlayerChoiceContext choiceContext,
        Player player,
        CardModel triggerSource,
        int linkedCount)
    {
        if (linkedCount <= 0)
            return;

        var opponents = player.GetAllOpponents();
        if (opponents.Count == 0)
            return;

        var target = player.RunState.Rng.CombatTargets.NextItem(opponents);
        if (target == null)
            return;

        await PowerCmd.Apply<VulnerablePower>(
            choiceContext,
            target,
            linkedCount,
            player.Creature,
            this);
    }
}
