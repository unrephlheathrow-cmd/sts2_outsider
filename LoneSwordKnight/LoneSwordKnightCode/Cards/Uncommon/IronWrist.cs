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
/// 钢铁手腕：1C，你的攻击对有格挡的敌人额外造成50%→75%伤害。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class IronWrist : LoneSwordCardModel
{
    public IronWrist() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithPower<IronWristPower>(50, 25, false);
        WithTips(_ => [HoverTipFactory.Static(StaticHoverTip.Block)]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<IronWristPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["IronWristPower"].IntValue,
            Owner.Creature,
            this);
    }
}
