using BaseLib.Abstracts;
using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Cards.Token;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Keywords;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 打量：1C，将抽牌堆中2张牌变为“时机”，敲后“寻回”。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class SizeUp : LoneSwordCardModel
{
    public SizeUp() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        WithKeyword(LoneSwordKeywords.Retrieve, UpgradeType.Add);
        WithVar("TransformCount", 2);
        WithTips(_ => [HoverTipFactory.FromCard<Opening>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var drawPile = PileType.Draw.GetPile(Owner);
        var transformable = drawPile.Cards.Where(c => c.IsTransformable).ToList();
        if (transformable.Count == 0)
            return;

        var count = Math.Min(DynamicVars["TransformCount"].IntValue, transformable.Count);
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, count);
        var selected = (await CardSelectCmd.FromCombatPile(
            choiceContext,
            drawPile,
            Owner,
            prefs,
            c => c.IsTransformable)).ToList();

        foreach (var card in selected)
            await CardCmd.TransformTo<Opening>(card);
    }
}
