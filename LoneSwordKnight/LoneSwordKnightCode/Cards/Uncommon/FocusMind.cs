using BaseLib.Abstracts;
using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 凝神：0C，谨慎，消耗（敲后取消消耗），将能量回复至上限。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class FocusMind : LoneSwordCardModel
{
    public FocusMind() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithKeywords(LoneSwordKeywords.Cautious, CardKeyword.Exhaust);
        WithKeyword(CardKeyword.Exhaust, UpgradeType.Remove);
        WithEnergyTip();
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.PlayerCombatState is not { } combatState)
            return;

        var missing = combatState.MaxEnergy - combatState.Energy;
        if (missing > 0)
            await PlayerCmd.GainEnergy(missing, Owner);
    }
}
