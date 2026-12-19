using BaseLib.Utils;
using Godot;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace LoneSwordKnight.Code.Potions;

/// <summary>
/// 急智喷剂（稀有）：从3张随机谨慎牌中选择1张加入你的手牌。这张牌在本场战斗可以免费打出。
/// </summary>
[Pool(typeof(LoneSwordKnightPotionPool))]
public sealed class QuickWitSprayPotion : LoneSwordPotionModel
{
    private static readonly Color GoldSplash = new(0.95f, 0.78f, 0.25f);

    public override PotionRarity Rarity => PotionRarity.Rare;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    public override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(LoneSwordKeywords.Cautious)
    ];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        NCombatRoom.Instance?.PlaySplashVfx(Owner.Creature, GoldSplash);

        var unlockState = Owner.UnlockState;
        var constraint = Owner.RunState.CardMultiplayerConstraint;
        var characterCandidates = CardFactory.FilterForCombat(
            Owner.Character.CardPool
                .GetUnlockedCards(unlockState, constraint)
                .Where(c => c.Keywords.Contains(LoneSwordKeywords.Cautious)))
            .ToList();

        IEnumerable<CardModel> pool = characterCandidates.Count >= 3
            ? characterCandidates
            : CardFactory.FilterForCombat(
                ModelDb.AllCardPools
                    .SelectMany(p => p.GetUnlockedCards(unlockState, constraint))
                    .Distinct()
                    .Where(c => c.Keywords.Contains(LoneSwordKeywords.Cautious)));

        var choices = CardFactory.GetDistinctForCombat(
            Owner,
            pool,
            3,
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
