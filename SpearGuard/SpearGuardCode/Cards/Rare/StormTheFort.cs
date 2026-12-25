using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Extensions;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Cards.Rare;

/// <summary>
/// 攻坚：2C，虚无（敲后去虚无），连携。造成 18 点伤害；击杀时获得 1 个额外回合并消耗此牌。连携：对全体敌人造成 10 点攻击伤害。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class StormTheFort : SpearGuardCardModel, ILinkedCard
{
    public StormTheFort() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithKeyword(CardKeyword.Ethereal, UpgradeType.Remove);
        WithKeywords(SpearGuardKeywords.Linked);
        WithDamage(18, 0);
        WithVar(new DamageVar("LinkedDamage", 10m, ValueProp.Move));
        WithTips(_ =>
        [
            HoverTipFactory.FromPower<ExtraTurnPower>(),
            HoverTipFactory.FromKeyword(CardKeyword.Exhaust)
        ]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var attack = await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_heavy_blunt")
            .Execute(choiceContext);

        if (!attack.Results.SelectMany(r => r).Any(r => r.WasTargetKilled))
            return;

        if (!CombatManager.Instance.IsOverOrEnding)
            await PowerCmd.Apply<ExtraTurnPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);

        if (Pile?.Type == PileType.Play)
            await CardCmd.Exhaust(choiceContext, this);
    }

    public async Task OnLinkedTrigger(
        PlayerChoiceContext choiceContext,
        Player player,
        CardModel triggerSource,
        int linkedCount)
    {
        var opponents = player.GetAllOpponents();
        if (opponents.Count == 0)
            return;

        await CreatureCmd.Damage(
            choiceContext,
            opponents,
            (DamageVar)DynamicVars["LinkedDamage"],
            player.Creature,
            this,
            null);
    }
}
