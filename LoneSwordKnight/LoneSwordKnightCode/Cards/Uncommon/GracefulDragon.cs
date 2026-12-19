using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 宛若游龙：2C，打10，随后获得目标标记数值50%→75%的格挡。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class GracefulDragon : LoneSwordCardModel
{
    public GracefulDragon() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithDamage(10);
        WithVar("BlockPercent", 50, 25);
        WithTips(_ =>
        [
            HoverTipFactory.FromPower<MarkPower>(),
            HoverTipFactory.Static(StaticHoverTip.Block)
        ]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var initialTargets = LoneSwordCmd.ResolveAttackTargets(Owner, cardPlay.Target, this);
        var markSnapshot = initialTargets.ToDictionary(t => t, t => t.GetMarkAmount());

        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        var totalMark = 0;
        foreach (var (target, beforeMark) in markSnapshot)
            totalMark += target.IsAlive ? target.GetMarkAmount() : beforeMark;

        var blockAmount = (int)Math.Floor(totalMark * DynamicVars["BlockPercent"].BaseValue / 100m);
        if (blockAmount > 0)
            await CreatureCmd.GainBlock(Owner.Creature, blockAmount, ValueProp.Move, cardPlay);
    }
}
