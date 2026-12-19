using BaseLib.Abstracts;
using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Keywords;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 精微剑：1C，打出谨慎牌时，获得等于手牌数100%（用于堆叠计数）的格挡，敲后固有。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class SubtleBlade : LoneSwordCardModel
{
    public SubtleBlade() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithKeyword(CardKeyword.Innate, UpgradeType.Add);
        WithPower<SubtleBladePower>(100, 0, false);
        WithTips(_ =>
        [
            HoverTipFactory.FromKeyword(LoneSwordKeywords.Cautious),
            HoverTipFactory.Static(StaticHoverTip.Block)
        ]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<SubtleBladePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["SubtleBladePower"].IntValue,
            Owner.Creature,
            this);
    }
}
