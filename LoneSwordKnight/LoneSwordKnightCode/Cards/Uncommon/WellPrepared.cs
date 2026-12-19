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
/// 有备无患：1C，回合结束时，手中每有一种词条的牌，获得3→4点格挡。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class WellPrepared : LoneSwordCardModel
{
    public WellPrepared() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithPower<WellPreparedPower>(3, 1, false);
        WithTips(_ => [HoverTipFactory.Static(StaticHoverTip.Block)]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<WellPreparedPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["WellPreparedPower"].IntValue,
            Owner.Creature,
            this);
    }
}
