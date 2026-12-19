using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Cards.Common;

/// <summary>
/// 长尾势：1C，对全体施加1→2层虚弱，进入侧手。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class LongTailGuard : LoneSwordCardModel
{
    public LongTailGuard() : base(1, CardType.Skill, CardRarity.Common, TargetType.AllEnemies)
    {
        WithPower<WeakPower>(1, 1, true);
        WithTips(_ => [HoverTipFactory.FromPower<BackhandStancePower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var enemies = Owner.GetAllOpponents();
        if (enemies.Count > 0)
            await PowerCmd.Apply<WeakPower>(choiceContext, enemies, DynamicVars["WeakPower"].IntValue, Owner.Creature, this);

        await LoneSwordCmd.EnterStance(choiceContext, Owner, StanceType.Backhand, this, cardPlay.PlayIndex);
    }
}
