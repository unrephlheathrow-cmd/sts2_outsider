using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 铮铮：X费，获得3点覆甲X次（最多6→7次），消耗。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class ClashingSteel : LoneSwordCardModel
{
    public ClashingSteel() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithKeywords(CardKeyword.Exhaust);
        WithPower<PlatingPower>(3, 0, true);
        WithVar("MaxCount", 6, 1);
    }

    protected override bool HasEnergyCostX => true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var times = Math.Min(ResolveEnergyXValue(), DynamicVars["MaxCount"].IntValue);
        if (times <= 0)
            return;

        var platingPerHit = DynamicVars["PlatingPower"].IntValue;
        for (var i = 0; i < times; i++)
            await PowerCmd.Apply<PlatingPower>(choiceContext, Owner.Creature, platingPerHit, Owner.Creature, this);
    }
}
