using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Patches;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Common;

/// <summary>
/// 振枪：3C，只能以处于「对峙」的敌人为目标，造成20→23点伤害。
/// 回合结束时，若本回合出牌数不超过4张且场上存在「对峙」敌人，自动对随机对峙敌人打出。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class ResonantSpear : SpearGuardCardModel, ICustomTargetFilterCard
{
    public ResonantSpear() : base(3, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithDamage(20, 3);
        WithTips(_ => [HoverTipFactory.FromPower<StandoffPower>()]);
    }

    protected override bool IsPlayable =>
        Owner?.GetStandoffOpponents().Count > 0;

    protected override bool ShouldGlowGoldInternal => IsPlayable;

    public bool IsCustomValidTarget(Creature target) => target.HasStandoff();

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target == null || !IsCustomValidTarget(cardPlay.Target))
            return;

        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_heavy_blunt")
            .Execute(choiceContext);
    }
}
