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
/// 持重：1C，清除并免疫脆弱（敲后同时清除并免疫易伤）。
/// </summary>
[Pool(typeof(SpearGuardCardPool))]
public sealed class SteadyResolve : SpearGuardCardModel
{
    public SteadyResolve() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithTips(c => c.IsUpgraded
            ? [HoverTipFactory.FromPower<FrailPower>(), HoverTipFactory.FromPower<VulnerablePower>()]
            : [HoverTipFactory.FromPower<FrailPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.Creature.GetPower<FrailPower>() is { } frail)
            await PowerCmd.Remove(frail);

        if (!IsUpgraded)
        {
            if (!Owner.Creature.HasPower<SteadyResolvePlusPower>())
                await PowerCmd.Apply<SteadyResolvePower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
            return;
        }

        if (Owner.Creature.GetPower<VulnerablePower>() is { } vuln)
            await PowerCmd.Remove(vuln);

        if (Owner.Creature.GetPower<SteadyResolvePower>() is { } baseResolve)
            await PowerCmd.Remove(baseResolve);

        await PowerCmd.Apply<SteadyResolvePlusPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    }
}
