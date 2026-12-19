using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using SpearGuard.Code.Powers;

namespace SpearGuard.Code.Patches;

/// <summary>
/// 空手（UnarmedPower）：将下一张攻击牌的基础伤害修改为 5（随后正常叠加力量、易伤、对峙、虚弱等增减伤）。
/// </summary>
[HarmonyPatch]
public static class UnarmedDamagePatch
{
    [HarmonyPatch(typeof(Hook), nameof(Hook.ModifyDamage), [
        typeof(IRunState),
        typeof(ICombatState),
        typeof(Creature),
        typeof(Creature),
        typeof(decimal),
        typeof(ValueProp),
        typeof(CardModel),
        typeof(CardPlay),
        typeof(ModifyDamageHookType),
        typeof(CardPreviewMode),
        typeof(IEnumerable<AbstractModel>)
    ], [
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Normal,
        ArgumentType.Ref
    ])]
    [HarmonyPrefix]
    public static void ModifyDamagePrefix(
        Creature? dealer,
        ref decimal damage,
        ValueProp props,
        CardModel? cardSource)
    {
        if (dealer == null || cardSource == null || cardSource.Type != CardType.Attack || !props.IsPoweredAttack())
            return;

        var unarmed = dealer.GetPower<UnarmedPower>();
        if (unarmed == null || unarmed.Amount <= 0 || unarmed.ShouldSkip(cardSource))
            return;

        damage = UnarmedPower.OverrideBaseDamage;
    }
}
