using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 左冲右突：1C，随机造成2次8→10点伤害；每击中一次「对峙」目标，获得2→3点临时敏捷。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class ChargeThrough : SpearGuardCardModel
{
    public ChargeThrough() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.RandomEnemy)
    {
        WithDamage(8, 2);
        WithVar("TempDexterity", 2, 1);
        WithTips(_ =>
        [
            HoverTipFactory.FromPower<StandoffPower>(),
            HoverTipFactory.FromPower<DexterityPower>()
        ]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var standoffEnemies = Owner.GetStandoffOpponents().ToHashSet();

        var result = await CommonActions.CardAttack(this, cardPlay)
            .WithHitCount(2)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        var standoffHits = result.Results
            .SelectMany(list => list)
            .Count(r => standoffEnemies.Contains(r.Receiver));

        if (standoffHits > 0)
        {
            await PowerCmd.Apply<SpeedPotionPower>(
                choiceContext,
                Owner.Creature,
                standoffHits * DynamicVars["TempDexterity"].IntValue,
                Owner.Creature,
                this);
        }
    }
}
