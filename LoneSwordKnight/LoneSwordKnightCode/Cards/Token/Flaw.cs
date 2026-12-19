using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Cards.Token;

/// <summary>
/// 破绽：0C，虚无，消耗，给予1→2层易伤，1层摧残。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class Flaw : LoneSwordCardModel
{
    public Flaw() : base(0, CardType.Skill, CardRarity.Token, TargetType.AnyEnemy)
    {
        WithKeywords(CardKeyword.Ethereal, CardKeyword.Exhaust);
        WithPower<VulnerablePower>(1, 1, true);
        WithPower<DebilitatePower>(1, 0, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target == null)
            return;

        await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, DynamicVars["VulnerablePower"].IntValue, Owner.Creature, this);
        await PowerCmd.Apply<DebilitatePower>(choiceContext, cardPlay.Target, DynamicVars["DebilitatePower"].IntValue, Owner.Creature, this);
    }
}
