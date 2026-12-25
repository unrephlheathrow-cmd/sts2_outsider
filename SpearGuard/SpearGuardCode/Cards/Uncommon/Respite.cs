using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 暂歇：0C，连携，消耗，获得2→3点能量。连携：获得1点能量。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Respite : SpearGuardCardModel, ILinkedCard
{
    public Respite() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithKeywords(SpearGuardKeywords.Linked, CardKeyword.Exhaust);
        WithVar("EnergyGain", 2, 1);
        WithVar("LinkedEnergy", 1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayerCmd.GainEnergy(DynamicVars["EnergyGain"].IntValue, Owner);
    }

    public async Task OnLinkedTrigger(
        PlayerChoiceContext choiceContext,
        Player player,
        CardModel triggerSource,
        int linkedCount)
    {
        await PlayerCmd.GainEnergy(DynamicVars["LinkedEnergy"].IntValue, player);
    }
}
