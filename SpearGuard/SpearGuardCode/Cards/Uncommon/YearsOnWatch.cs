using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Keywords;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Uncommon;

/// <summary>
/// 多年站岗：1C，触发连携时，每触发 1 张牌获得 2→3 点格挡。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class YearsOnWatch : SpearGuardCardModel
{
    public YearsOnWatch() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithVar("LinkedBlock", 2, 1);
        WithTips(_ => [HoverTipFactory.FromKeyword(SpearGuardKeywords.Linked)]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<YearsOnWatchPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["LinkedBlock"].IntValue,
            Owner.Creature,
            this);
    }
}
