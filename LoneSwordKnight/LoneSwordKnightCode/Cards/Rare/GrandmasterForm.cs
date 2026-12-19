using BaseLib.Abstracts;
using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 巅峰形态：3C，虚无（敲后取消虚无），敌人的易伤、虚弱、中毒和标记始终保持为最高状态（触发也不会清空）。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class GrandmasterForm : LoneSwordCardModel
{
    public GrandmasterForm() : base(3, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithKeywords(CardKeyword.Ethereal);
        WithKeyword(CardKeyword.Ethereal, UpgradeType.Remove);
        WithPower<GrandmasterFormPower>(1, 0, false);
        WithTips(_ =>
        [
            HoverTipFactory.FromPower<VulnerablePower>(),
            HoverTipFactory.FromPower<WeakPower>(),
            HoverTipFactory.FromPower<PoisonPower>(),
            HoverTipFactory.FromPower<MarkPower>()
        ]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<GrandmasterFormPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }
}
