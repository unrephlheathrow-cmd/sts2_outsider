using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Cards.Ancient;
using SpearGuard.Code.Character;
using SpearGuard.Code.Commands;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Basic;

/// <summary>
/// 长矛突刺（基础）：2→1C，对目标施加1层对峙，随后造成8→10点伤害。（古老牙齿先古变化：冲阵）
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class SpearThrust : SpearGuardCardModel, IStandoffApplierCard, ITranscendenceCard
{
    public CardModel GetTranscendenceTransformedCard() => ModelDb.Card<ChargeFormation>();

    public SpearThrust() : base(2, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
    {
        WithCostUpgradeBy(-1);
        WithPower<StandoffPower>(1, 0, true);
        WithDamage(8, 2);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target != null && cardPlay.Target.IsAlive)
        {
            await SpearGuardCmd.ApplyStandoff(
                choiceContext,
                cardPlay.Target,
                DynamicVars["StandoffPower"].IntValue,
                Owner.Creature,
                this);
        }

        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
}
