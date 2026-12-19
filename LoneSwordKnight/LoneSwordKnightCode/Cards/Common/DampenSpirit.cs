using BaseLib.Abstracts;
using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Cards.Common;

/// <summary>
/// 打击气焰：2C，永久降低一名敌人3点力量，消耗，敲后保留。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class DampenSpirit : LoneSwordCardModel
{
    public DampenSpirit() : base(2, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithKeywords(CardKeyword.Exhaust);
        WithKeyword(CardKeyword.Retain, UpgradeType.Add);
        WithVar("StrengthLoss", 3);
        WithTips(_ => [HoverTipFactory.FromPower<StrengthPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target == null)
            return;

        await PowerCmd.Apply<StrengthPower>(
            choiceContext,
            cardPlay.Target,
            -DynamicVars["StrengthLoss"].IntValue,
            Owner.Creature,
            this);
    }
}
