using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Extensions;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 迫近：2C，将目标的“标记”数翻倍。敲后效果：每次打出后减一费。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class CloseIn : LoneSwordCardModel
{
    public CloseIn() : base(2, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithTips(_ => [HoverTipFactory.FromPower<MarkPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target != null)
        {
            var currentMark = cardPlay.Target.GetMarkAmount();
            if (currentMark > 0)
                await LoneSwordCmd.ApplyMark(choiceContext, cardPlay.Target, currentMark, Owner.Creature, this);
        }

        if (IsUpgraded)
            EnergyCost.AddThisCombat(-1);
    }
}
