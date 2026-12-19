using BaseLib.Abstracts;
using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 势如破竹：0C，击杀敌人时，进入“双手”，敲后固有。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class Unstoppable : LoneSwordCardModel
{
    public Unstoppable() : base(0, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithKeyword(CardKeyword.Innate, UpgradeType.Add);
        WithPower<UnstoppablePower>(1, 0, false);
        WithTips(_ => [HoverTipFactory.FromPower<TwoHandedStancePower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<UnstoppablePower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }
}
