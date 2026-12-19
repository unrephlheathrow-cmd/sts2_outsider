using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Keywords;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 杀手锏：2C，谨慎，打24→28，“易伤”“摧残”的效果在此牌上翻倍。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class TrumpCard : LoneSwordCardModel
{
    public TrumpCard() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithKeywords(LoneSwordKeywords.Cautious);
        WithDamage(24, 4);
        WithTips(_ =>
        [
            HoverTipFactory.FromPower<VulnerablePower>(),
            HoverTipFactory.FromPower<DebilitatePower>()
        ]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_heavy_blunt")
            .Execute(choiceContext);
    }
}
