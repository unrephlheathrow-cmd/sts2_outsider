using BaseLib.Abstracts;
using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Cards.Ancient;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Cards.Basic;

/// <summary>
/// 直刺：1C，打7→10，切换入正手。（古老牙齿先古变化：贯穿）
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class DirectThrust : LoneSwordCardModel, ITranscendenceCard
{
    public CardModel GetTranscendenceTransformedCard() => ModelDb.Card<Impale>();
    public DirectThrust() : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
    {
        WithDamage(7, 3);
        WithTips(_ => [HoverTipFactory.FromPower<ForehandStancePower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        await LoneSwordCmd.EnterStance(choiceContext, Owner, StanceType.Forehand, this, cardPlay.PlayIndex);
    }
}
