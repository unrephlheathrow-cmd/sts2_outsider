using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 兵来将挡：1C，回合结束时若打出不超过 4 张牌，获得 10→13 点格挡。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class MeetTheFoe : SpearGuardCardModel
{
    public MeetTheFoe() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithVar("PlayLimit", MeetTheFoePower.MaxPlays);
        WithVar("BlockGain", 10, 3);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<MeetTheFoePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["BlockGain"].IntValue,
            Owner.Creature,
            this);
    }
}
