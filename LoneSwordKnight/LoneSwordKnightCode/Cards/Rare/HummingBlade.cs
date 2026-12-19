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
/// 嗡鸣剑：1C→0C，每回合首次施加标记时，抽2张牌。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class HummingBlade : LoneSwordCardModel
{
    public HummingBlade() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithCostUpgradeBy(-1);
        WithPower<HummingBladePower>(2, 0, false);
        WithTips(_ => [HoverTipFactory.FromPower<MarkPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<HummingBladePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["HummingBladePower"].IntValue,
            Owner.Creature,
            this);
    }
}
