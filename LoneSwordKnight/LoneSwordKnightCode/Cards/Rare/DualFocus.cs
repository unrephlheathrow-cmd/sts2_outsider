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
/// 一心二用：1C，触发标记时，对其余敌人造成9→12点伤害。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class DualFocus : LoneSwordCardModel
{
    public DualFocus() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithPower<DualFocusPower>(9, 3, false);
        WithTips(_ => [HoverTipFactory.FromPower<MarkPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<DualFocusPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["DualFocusPower"].IntValue,
            Owner.Creature,
            this);
    }
}
