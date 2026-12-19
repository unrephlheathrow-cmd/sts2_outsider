using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace LoneSwordKnight.Code.Cards.Common;

/// <summary>
/// 定点打击：1C，打8→11，标记9。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class PinpointStrike : LoneSwordCardModel
{
    public PinpointStrike() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithDamage(8, 3);
        WithTags(CardTag.Strike);
        WithPower<MarkPower>(9, 0, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        if (cardPlay.Target != null)
            await LoneSwordCmd.ApplyMark(choiceContext, cardPlay.Target, DynamicVars["MarkPower"].IntValue, Owner.Creature, this);
    }
}
