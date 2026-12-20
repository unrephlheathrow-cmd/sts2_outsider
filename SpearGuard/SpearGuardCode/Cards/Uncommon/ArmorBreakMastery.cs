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

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 破甲专精：2C，连携，造成11点伤害，给予3→4层易伤。连携：给予所有敌人1→2层易伤。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class ArmorBreakMastery : SpearGuardCardModel, ILinkedCard
{
    public ArmorBreakMastery() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithKeywords(SpearGuardKeywords.Linked);
        WithDamage(11, 0);
        WithPower<VulnerablePower>(3, 1, true);
        WithVar("LinkedVulnerable", 1, 1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_heavy_blunt")
            .Execute(choiceContext);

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
        var opponents = player.GetAllOpponents();
        if (opponents.Count > 0)
        {
            await PowerCmd.Apply<VulnerablePower>(
                choiceContext,
                opponents,
                DynamicVars["LinkedVulnerable"].IntValue,
                player.Creature,
                this);
        }
    }
}
