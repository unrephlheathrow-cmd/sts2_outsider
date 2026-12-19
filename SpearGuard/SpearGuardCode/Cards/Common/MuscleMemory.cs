using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 肌肉记忆：2C，连携，获得1→2点力量。连携：获得1层覆甲，此牌本场战斗耗能永久减1→2。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class MuscleMemory : SpearGuardCardModel, ILinkedCard
{
    public MuscleMemory() : base(2, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithKeywords(SpearGuardKeywords.Linked);
        WithPower<StrengthPower>(1, 1, true);
        WithPower<PlatingPower>(1, 0, true);
        WithVar("CostReduction", 1, 1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<StrengthPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["StrengthPower"].IntValue,
            Owner.Creature,
            this);
    }

    public async Task OnLinkedTrigger(
        PlayerChoiceContext choiceContext,
        Player player,
        CardModel triggerSource,
        int linkedCount)
    {
        await PowerCmd.Apply<PlatingPower>(
            choiceContext,
            player.Creature,
            DynamicVars["PlatingPower"].IntValue,
            player.Creature,
            this);

        EnergyCost.AddThisCombat(-DynamicVars["CostReduction"].IntValue);
    }
}
