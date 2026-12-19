using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Common;

/// <summary>
/// 冒进：2C，对全体打12→15，进入侧手。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class RecklessAdvance : LoneSwordCardModel
{
    public RecklessAdvance() : base(2, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
    {
        WithDamage(12, 3);
        WithTips(_ => [HoverTipFactory.FromPower<BackhandStancePower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        await LoneSwordCmd.EnterStance(choiceContext, Owner, StanceType.Backhand, this, cardPlay.PlayIndex);
    }
}
