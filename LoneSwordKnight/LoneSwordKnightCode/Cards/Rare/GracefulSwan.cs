using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 翩若惊鸿：2C，正、侧手相互直接转换时（不通过默认状态直接换），抽2→3弃1。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class GracefulSwan : LoneSwordCardModel
{
    public GracefulSwan() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithPower<GracefulSwanPower>(2, 1, false);
        WithTips(_ =>
        [
            HoverTipFactory.FromPower<ForehandStancePower>(),
            HoverTipFactory.FromPower<BackhandStancePower>()
        ]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<GracefulSwanPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["GracefulSwanPower"].IntValue,
            Owner.Creature,
            this);
    }
}
