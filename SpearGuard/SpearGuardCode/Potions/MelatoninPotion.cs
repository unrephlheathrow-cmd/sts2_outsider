using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Potions;

/// <summary>
/// 褪黑素（罕见）：从 3 张随机连携牌中选择 1 张加入手牌，本场战斗可免费打出。
/// </summary>
[Pool(typeof(SpearGuardPotionPool))]
public sealed class MelatoninPotion : SpearGuardPotionModel
{
    private static readonly Color IndigoSplash = new(0.32f, 0.36f, 0.72f);

    public override PotionRarity Rarity => PotionRarity.Uncommon;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(3)
    ];

    public override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(SpearGuardKeywords.Linked)
    ];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        NCombatRoom.Instance?.PlaySplashVfx(Owner.Creature, IndigoSplash);

        var pool = CardFactory.FilterForCombat(
            ModelDb.CardPool<SpearGuardCardPool>().AllCards
                .Where(c => c.Keywords.Contains(SpearGuardKeywords.Linked) && c.Rarity != CardRarity.Ancient));

        var choices = CardFactory.GetDistinctForCombat(
            Owner,
            pool,
            DynamicVars.Cards.IntValue,
            Owner.RunState.Rng.CombatCardGeneration).ToList();

        if (choices.Count == 0)
            return;

        var chosen = await CardSelectCmd.FromChooseACardScreen(choiceContext, choices, Owner, true);
        if (chosen == null)
            return;

        chosen.EnergyCost.SetThisCombat(0, false);
        await CardPileCmd.AddGeneratedCardToCombat(chosen, PileType.Hand, Owner, CardPilePosition.Bottom);
    }
}
