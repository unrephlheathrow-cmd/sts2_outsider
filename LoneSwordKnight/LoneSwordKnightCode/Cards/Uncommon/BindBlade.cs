using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 绞剑：1C，本回合减少目标5→7点力量，正手：给予1层易伤。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class BindBlade : LoneSwordCardModel
{
    public BindBlade() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithVar("StrengthLoss", 5, 2);
        WithPower<VulnerablePower>(1, 0, true);
        WithTips(_ =>
        [
            HoverTipFactory.FromPower<StrengthPower>(),
            HoverTipFactory.FromPower<ForehandStancePower>()
        ]);
    }

    protected override bool ShouldGlowGoldInternal =>
        Owner?.Creature.HasPower<ForehandStancePower>() == true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target == null)
            return;

        await PowerCmd.Apply<DarkShacklesPower>(
            choiceContext,
            cardPlay.Target,
            DynamicVars["StrengthLoss"].IntValue,
            Owner.Creature,
            this);

        if (Owner.Creature.HasPower<ForehandStancePower>() && cardPlay.Target.IsAlive)
        {
            await PowerCmd.Apply<VulnerablePower>(
                choiceContext,
                cardPlay.Target,
                DynamicVars["VulnerablePower"].IntValue,
                Owner.Creature,
                this);
        }
    }
}
