using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 剑气：1C，打出原费用大于等于2费的牌时，对敌全体打6→8。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class SwordAura : LoneSwordCardModel
{
    public SwordAura() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithPower<SwordAuraPower>(6, 2, false);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SwordAuraPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["SwordAuraPower"].IntValue,
            Owner.Creature,
            this);
    }
}
