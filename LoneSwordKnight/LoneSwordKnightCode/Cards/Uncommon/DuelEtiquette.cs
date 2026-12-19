using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 决斗礼仪：X费牌，你接下来的X回合开始时，切入正手状态，敲后为X+1回合。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class DuelEtiquette : LoneSwordCardModel
{
    public DuelEtiquette() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithTips(_ => [HoverTipFactory.FromPower<ForehandStancePower>()]);
    }

    protected override bool HasEnergyCostX => true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var turns = ResolveEnergyXValue() + (IsUpgraded ? 1 : 0);
        if (turns <= 0)
            return;

        await PowerCmd.Apply<DuelEtiquettePower>(choiceContext, Owner.Creature, turns, Owner.Creature, this);
    }
}
