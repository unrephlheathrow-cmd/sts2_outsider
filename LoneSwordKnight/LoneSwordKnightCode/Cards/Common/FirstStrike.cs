using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace LoneSwordKnight.Code.Cards.Common;

/// <summary>
/// 先攻：0C，固有，消耗，打10，标记10，敲后标记15。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class FirstStrike : LoneSwordCardModel
{
    public FirstStrike() : base(0, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithKeywords(CardKeyword.Innate, CardKeyword.Exhaust);
        WithDamage(10);
        WithPower<MarkPower>(10, 5, true);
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
