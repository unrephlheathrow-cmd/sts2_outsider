using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Cards.Token;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Common;

/// <summary>
/// 羞辱：1C，标记10→15，如果目标意图不是攻击，将一张“时机”加入手牌。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class Taunt : LoneSwordCardModel
{
    public Taunt() : base(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithPower<MarkPower>(10, 5, true);
        WithTips(_ => [HoverTipFactory.FromCard<Opening>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target == null)
            return;

        await LoneSwordCmd.ApplyMark(choiceContext, cardPlay.Target, DynamicVars["MarkPower"].IntValue, Owner.Creature, this);

        if (!cardPlay.Target.IntendsToAttack() && CombatState != null)
        {
            var opening = CombatState.CreateCard<Opening>(Owner);
            await CardPileCmd.AddGeneratedCardToCombat(opening, PileType.Hand, Owner, CardPilePosition.Bottom);
        }
    }
}
