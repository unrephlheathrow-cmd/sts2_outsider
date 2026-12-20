using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 舞枪：3C，对所有敌人造成9→11点伤害2次，场上每有一个「对峙」目标，多造成一段伤害。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class SpearDance : SpearGuardCardModel
{
    public SpearDance() : base(3, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
    {
        WithDamage(9, 2);
        WithTips(_ => [HoverTipFactory.FromPower<StandoffPower>()]);
    }

    protected override bool ShouldGlowGoldInternal =>
        Owner?.GetStandoffOpponents().Count > 0;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var hitCount = 2 + Owner.GetStandoffOpponents().Count;
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitCount(hitCount)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
}
