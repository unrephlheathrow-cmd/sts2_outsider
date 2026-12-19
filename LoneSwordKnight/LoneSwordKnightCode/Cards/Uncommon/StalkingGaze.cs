using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Cards.Token;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Events;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 虎视：1C，进入正手，在抽牌堆中加入一张“破绽”，敲后弃牌堆也塞一张。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class StalkingGaze : LoneSwordCardModel
{
    public StalkingGaze() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithTips(_ =>
        [
            HoverTipFactory.FromPower<ForehandStancePower>(),
            HoverTipFactory.FromCard<Flaw>()
        ]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await LoneSwordCmd.EnterStance(choiceContext, Owner, StanceType.Forehand, this, cardPlay.PlayIndex);

        if (CombatState == null)
            return;

        var drawFlaw = CombatState.CreateCard<Flaw>(Owner);
        var drawRes = await CardPileCmd.AddGeneratedCardToCombat(drawFlaw, PileType.Draw, Owner, CardPilePosition.Random);

        if (IsUpgraded)
        {
            var discardFlaw = CombatState.CreateCard<Flaw>(Owner);
            var discardRes = await CardPileCmd.AddGeneratedCardToCombat(discardFlaw, PileType.Discard, Owner, CardPilePosition.Bottom);
            CardCmd.PreviewCardPileAdd([drawRes, discardRes]);
        }
        else
        {
            CardCmd.PreviewCardPileAdd(drawRes);
        }
    }
}
