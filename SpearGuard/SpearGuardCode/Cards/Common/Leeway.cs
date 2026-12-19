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
/// 余地：1C，连携，获得8→10点格挡。连携：给予全体敌人1→2层虚弱。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Leeway : SpearGuardCardModel, ILinkedCard
{
    public Leeway() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithKeywords(SpearGuardKeywords.Linked);
        WithBlock(8, 2);
        WithPower<WeakPower>(1, 1, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardBlock(this, cardPlay);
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
            await PowerCmd.Apply<WeakPower>(
                choiceContext,
                opponents,
                DynamicVars["WeakPower"].IntValue,
                player.Creature,
                this);
        }
    }
}
