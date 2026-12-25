using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 武器大师：2C（敲后固有），回合开始时选择手中 1 张攻击牌，将其复制品洗入抽牌堆。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class WeaponMaster : SpearGuardCardModel
{
    public WeaponMaster() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithKeyword(CardKeyword.Innate, UpgradeType.Add);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<WeaponMasterPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }
}
