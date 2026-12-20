using BaseLib.Abstracts;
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
/// 精益求精：1C，虚无（敲后取消）。每回合第 2 次触发连携时，获得 2 点能量。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class StriveForPerfection : SpearGuardCardModel
{
    public StriveForPerfection() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithKeyword(CardKeyword.Ethereal, UpgradeType.Remove);
        WithVar("EnergyGain", 2);
        WithTips(_ => [HoverTipFactory.FromKeyword(SpearGuardKeywords.Linked)]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<StriveForPerfectionPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["EnergyGain"].IntValue,
            Owner.Creature,
            this);
    }
}
