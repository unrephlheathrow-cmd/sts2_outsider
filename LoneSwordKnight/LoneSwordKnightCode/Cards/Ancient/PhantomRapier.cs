using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Keywords;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Ancient;

/// <summary>
/// 幽冥绣剑（先古卡牌，尘封魔典）：1C→0C，固有，“谨慎”词条不再限制你，“谨慎”手牌获得保留。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class PhantomRapier : LoneSwordCardModel
{
    public PhantomRapier() : base(1, CardType.Power, CardRarity.Ancient, TargetType.Self)
    {
        WithCostUpgradeBy(-1);
        WithKeywords(CardKeyword.Innate);
        WithPower<PhantomRapierPower>(1, 0, false);
        WithTips(_ =>
        [
            HoverTipFactory.FromKeyword(LoneSwordKeywords.Cautious),
            HoverTipFactory.FromKeyword(CardKeyword.Retain)
        ]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<PhantomRapierPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }
}
