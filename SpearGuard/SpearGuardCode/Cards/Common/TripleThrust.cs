using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 三连击：2C，造成2段8→10点伤害；若目标处于「对峙」，再造成一次伤害（共3段）。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class TripleThrust : SpearGuardCardModel
{
    public TripleThrust() : base(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithDamage(8, 2);
        WithTips(_ => [HoverTipFactory.FromPower<StandoffPower>()]);
    }

    protected override bool ShouldGlowGoldInternal =>
        Owner?.GetStandoffOpponents().Count > 0;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var hitCount = cardPlay.Target.HasStandoff() ? 3 : 2;
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitCount(hitCount)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
}
