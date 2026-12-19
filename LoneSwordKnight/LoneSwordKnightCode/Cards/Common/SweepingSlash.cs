using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Common;

/// <summary>
/// 大开大合：2C，对全体打8→12，触发全体标记。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class SweepingSlash : LoneSwordCardModel
{
    public SweepingSlash() : base(2, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
    {
        WithDamage(8, 4);
        WithTips(_ => [HoverTipFactory.FromPower<MarkPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        await LoneSwordCmd.TriggerMarkAll(choiceContext, Owner, 1, this);
    }
}
