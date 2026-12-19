using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 乱剑：X费，随机造成X次8→10点伤害，每打中标记目标一次，下回合额外获得1能量。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class WildFlurry : LoneSwordCardModel
{
    public WildFlurry() : base(0, CardType.Attack, CardRarity.Rare, TargetType.RandomEnemy)
    {
        WithDamage(8, 2);
        WithEnergyTip();
        WithTips(_ => [HoverTipFactory.FromPower<MarkPower>()]);
    }

    protected override bool HasEnergyCostX => true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var hitCount = ResolveEnergyXValue();
        if (hitCount <= 0)
            return;

        var markedEnemies = Owner.GetAllOpponents()
            .Where(e => e.GetMarkAmount() > 0)
            .ToHashSet();

        var result = await CommonActions.CardAttack(this, cardPlay)
            .WithHitCount(hitCount)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        var markedHits = result.Results
            .SelectMany(list => list)
            .Count(r => markedEnemies.Contains(r.Receiver));

        if (markedHits > 0)
            await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, Owner.Creature, markedHits, Owner.Creature, this);
    }
}
