using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 以眼还眼：1C，本回合每受 1 次攻击，下回合获得 4→5 点临时力量。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class EyeForAnEye : SpearGuardCardModel
{
    public EyeForAnEye() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        WithVar("TempStrength", 4, 1);
        WithTips(_ => [HoverTipFactory.FromPower<StrengthPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<EyeForAnEyePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["TempStrength"].IntValue,
            Owner.Creature,
            this);
    }
}
