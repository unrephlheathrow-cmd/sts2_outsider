using BaseLib.Abstracts;
using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 震荡剑：1C，虚无（敲后去除），标记触发伤害可受“易伤”“摧残”影响。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class ResonantBlade : LoneSwordCardModel
{
    public ResonantBlade() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithKeywords(CardKeyword.Ethereal);
        WithKeyword(CardKeyword.Ethereal, UpgradeType.Remove);
        WithPower<ResonantBladePower>(1, 0, false);
        WithTips(_ =>
        [
            HoverTipFactory.FromPower<MarkPower>(),
            HoverTipFactory.FromPower<VulnerablePower>(),
            HoverTipFactory.FromPower<DebilitatePower>()
        ]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<ResonantBladePower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }
}
