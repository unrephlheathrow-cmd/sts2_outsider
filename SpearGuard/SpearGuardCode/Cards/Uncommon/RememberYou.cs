using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 记住你了：1C，给予所有敌人1→2层易伤；下回合开始时对本回合攻击你的每个敌人施加1层对峙。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class RememberYou : SpearGuardCardModel, IStandoffApplierCard
{
    public RememberYou() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AllEnemies)
    {
        WithPower<VulnerablePower>(1, 1, true);
        WithPower<StandoffPower>(1, 0, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var opponents = Owner.GetAllOpponents();
        if (opponents.Count > 0)
        {
            await PowerCmd.Apply<VulnerablePower>(
                choiceContext,
                opponents,
                DynamicVars["VulnerablePower"].IntValue,
                Owner.Creature,
                this);
        }

        await PowerCmd.Apply<RememberYouPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["StandoffPower"].IntValue,
            Owner.Creature,
            this);
    }
}
