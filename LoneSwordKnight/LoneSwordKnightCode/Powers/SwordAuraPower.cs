using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace LoneSwordKnight.Code.Powers;

/// <summary>
/// 剑气：打出原费用大于等于 2 费的牌时，对所有敌人造成 {Amount} 点伤害。
/// </summary>
public sealed class SwordAuraPower : LoneSwordPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner?.Creature != Owner || Owner.Player == null || Amount <= 0)
            return;

        if (cardPlay.Card.EnergyCost.CostsX || cardPlay.Card.EnergyCost.GetWithModifiers(CostModifiers.None) < 2)
            return;

        var enemies = Owner.Player.GetAllOpponents();
        if (enemies.Count == 0)
            return;

        Flash();
        await CreatureCmd.Damage(choiceContext, enemies, Amount, ValueProp.Unpowered, Owner, null, null);
    }
}
