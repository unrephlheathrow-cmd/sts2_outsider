using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Core;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 远距打击：1C，打击，造成11→13点伤害。打出前的计数器每有8→6层，使目标本回合临时失去1点力量。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class LongRangeStrike : SpearGuardCardModel
{
    public LongRangeStrike() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithTags(CardTag.Strike);
        WithDamage(11, 2);
        WithVar("CounterStep", 8, -2);
        WithTips(_ => [HoverTipFactory.FromPower<StrengthPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var countBefore = SpearGuardModel.GetCrossTurnPlayCountBeforeCard(Owner, this);
        var strengthLoss = countBefore / DynamicVars["CounterStep"].IntValue;

        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        if (strengthLoss > 0 && cardPlay.Target != null && cardPlay.Target.IsAlive)
        {
            await PowerCmd.Apply<DarkShacklesPower>(
                choiceContext,
                cardPlay.Target,
                strengthLoss,
                Owner.Creature,
                this);
        }
    }
}
