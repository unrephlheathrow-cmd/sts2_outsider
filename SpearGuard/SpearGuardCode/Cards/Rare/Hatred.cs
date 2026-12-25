using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 憎恨：1→0C，造成 7 点伤害。施加对峙时将伤害增加 6（手牌/抽牌堆/弃牌堆），若在弃牌堆则放回手牌。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class Hatred : SpearGuardCardModel
{
    public Hatred() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithCostUpgradeBy(-1);
        WithDamage(7, 0);
        WithVar("DamageIncrease", 6);
        WithTips(_ => [HoverTipFactory.FromPower<StandoffPower>()]);
    }

    public void IncreaseDamageFromStandoff()
    {
        DynamicVars.Damage.BaseValue += DynamicVars["DamageIncrease"].BaseValue;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
}
