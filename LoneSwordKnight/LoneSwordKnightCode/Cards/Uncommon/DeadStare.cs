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
/// 死盯：1C，你施加标记时，额外施加4→6点。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class DeadStare : LoneSwordCardModel
{
    public DeadStare() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithPower<DeadStarePower>(4, 2, false);
        WithTips(_ => [HoverTipFactory.FromPower<MarkPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<DeadStarePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["DeadStarePower"].IntValue,
            Owner.Creature,
            this);
    }
}
