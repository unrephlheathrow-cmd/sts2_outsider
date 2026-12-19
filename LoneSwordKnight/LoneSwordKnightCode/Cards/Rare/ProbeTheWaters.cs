using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Keywords;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 试水：1C，进入侧手，打9→12，寻回。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class ProbeTheWaters : LoneSwordCardModel
{
    public ProbeTheWaters() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithKeywords(LoneSwordKeywords.Retrieve);
        WithDamage(9, 3);
        WithTips(_ => [HoverTipFactory.FromPower<BackhandStancePower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await LoneSwordCmd.EnterStance(choiceContext, Owner, StanceType.Backhand, this, cardPlay.PlayIndex);

        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
}
