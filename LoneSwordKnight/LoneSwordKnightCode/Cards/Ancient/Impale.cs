using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Ancient;

/// <summary>
/// 贯穿（先古卡牌，古老牙齿变化自“直刺”）：1C，打19→24，切换入“双手”。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class Impale : LoneSwordCardModel
{
    public Impale() : base(1, CardType.Attack, CardRarity.Ancient, TargetType.AnyEnemy)
    {
        WithDamage(19, 5);
        WithTips(_ => [HoverTipFactory.FromPower<TwoHandedStancePower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_heavy_blunt")
            .Execute(choiceContext);

        await LoneSwordCmd.EnterStance(choiceContext, Owner, StanceType.TwoHanded, this, cardPlay.PlayIndex);
    }
}
