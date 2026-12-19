using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 重装：2C，获得12→15点格挡，给予所有敌人1层虚弱，并将所有当前「对峙」增加1回合。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class HeavyArmor : SpearGuardCardModel
{
    public HeavyArmor() : base(2, CardType.Skill, CardRarity.Common, TargetType.AllEnemies)
    {
        WithBlock(12, 3);
        WithPower<WeakPower>(1, 0, true);
        WithTips(_ => [HoverTipFactory.FromPower<StandoffPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardBlock(this, cardPlay);

        var opponents = Owner.GetAllOpponents();
        if (opponents.Count > 0)
        {
            await PowerCmd.Apply<WeakPower>(
                choiceContext,
                opponents,
                DynamicVars["WeakPower"].IntValue,
                Owner.Creature,
                this);
        }

        var standoffEnemies = Owner.GetStandoffOpponents();
        foreach (var enemy in standoffEnemies)
            await SpearGuardCmd.ApplyStandoff(choiceContext, enemy, 1, Owner.Creature, this);
    }
}
