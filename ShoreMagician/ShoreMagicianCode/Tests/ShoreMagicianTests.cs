using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Enchantments;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Enchantments;
using ShoreMagician.Code.Cards.Basic;
using ShoreMagician.Code.Cards.Rare;
using ShoreMagician.Code.Cards.Uncommon;
using ShoreMagician.Code.Commands;
using ShoreMagician.Code.Extensions;
using ShoreMagician.Code.Keywords;
using ShoreMagician.Code.Powers;

namespace ShoreMagician.Code.Tests;

public sealed class ShoreMagicianTests
{
    [CardTest(typeof(Character.ShoreMagician))]
    public IEnumerable<CardTestCase> PlayAllShoreMagicianCards(CharacterModel character)
    {
        return character.CardPool.AllCards.Select(model => new CardTestCase(model.GetType().Name, async ctx =>
        {
            var card = ctx.Combat.CreateCard(model, ctx.Player);
            await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, ctx.Player);

            var title = card.Title;
            var description = card.GetDescriptionForPile(PileType.Hand);
            Assert.IsTrue(!string.IsNullOrEmpty(title) && !title.Contains(card.Id.Entry),
                $"Title for {card.Id.Entry} looks unresolved: '{title}'.");
            Assert.IsTrue(!string.IsNullOrEmpty(description) && !description.Contains(card.Id.Entry),
                $"Description for {card.Id.Entry} looks unresolved: '{description}'.");
            Assert.IsTrue(!description.Contains('{') && !description.Contains('}'),
                $"Description for {card.Id.Entry} contains unresolved SmartFormat braces: '{description}'.");

            if (card.IsUpgradable)
            {
                var upgraded = ctx.Combat.CreateCard(model, ctx.Player);
                CardCmd.Upgrade(upgraded);
                var upgDesc = upgraded.GetDescriptionForPile(PileType.Hand);
                Assert.IsTrue(!string.IsNullOrEmpty(upgDesc) && !upgDesc.Contains('{') && !upgDesc.Contains('}'),
                    $"Upgraded description for {card.Id.Entry} contains unresolved braces: '{upgDesc}'.");
            }

            var target = card.TargetType == TargetType.AnyEnemy
                ? ctx.Combat.HittableEnemies.FirstOrDefault()
                : null;
            if (target != null)
            {
                await CreatureCmd.SetMaxHp(target, 9999);
                await CreatureCmd.SetCurrentHp(target, 9999);
            }

            await ctx.PlayCard(card, target);

            PlayerCmd.EndTurn(ctx.Player, false);

            var card2 = ctx.Combat.CreateCard(model, ctx.Player);
            await CardPileCmd.AddGeneratedCardToCombat(card2, PileType.Draw, ctx.Player, CardPilePosition.Top);
            await CardPileCmd.Draw(new BlockingPlayerChoiceContext(), ctx.Player);

            var card3 = ctx.Combat.CreateCard(model, ctx.Player);
            await CardPileCmd.AddGeneratedCardToCombat(card3, PileType.Hand, ctx.Player);
            await CardCmd.Exhaust(new BlockingPlayerChoiceContext(), card3);

            var card4 = ctx.Combat.CreateCard(model, ctx.Player);
            await CardPileCmd.AddGeneratedCardToCombat(card4, PileType.Hand, ctx.Player);
            await CardCmd.Discard(new BlockingPlayerChoiceContext(), card4);

            var strike = ctx.Combat.CreateCard(ModelDb.Card<StrikeIronclad>(), ctx.Player);
            var defend = ctx.Combat.CreateCard(ModelDb.Card<DefendIronclad>(), ctx.Player);
            await CardPileCmd.AddGeneratedCardToCombat(strike, PileType.Hand, ctx.Player);
            await CardPileCmd.AddGeneratedCardToCombat(defend, PileType.Hand, ctx.Player);
            await ctx.PlayCard(strike, target);
            await ctx.PlayCard(defend, null);
        }));
    }

    [CardTest(typeof(Character.ShoreMagician))]
    public async Task SpellNodeGrantsBlockAndClonesKeepActiveSwift(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var spellNode = await ctx.AddCardToHand<SpellNode>();
        Assert.AreEqual(CardType.Skill, spellNode.Type, "SpellNode should be a Skill card.");
        Assert.AreEqual(3, spellNode.DynamicVars.Block.IntValue, "Base SpellNode should grant 3 Block.");

        await ShoreMagicianCmd.EnchantCard<Swift>(choice, ctx.Player, spellNode, 2, null);

        var blockBefore = ctx.Player.Creature.Block;
        await ctx.PlayCard(spellNode);
        // 3 Block from SpellNode + 4 Block from starter relic EnchantedBuckler (first Enchanted card this turn).
        Assert.AreEqual(blockBefore + 7, ctx.Player.Creature.Block,
            "Playing first Enchanted base SpellNode should grant 3 (SpellNode) + 4 (EnchantedBuckler) = 7 Block.");

        var clones = PileType.Draw.GetPile(ctx.Player).Cards
            .Concat(PileType.Discard.GetPile(ctx.Player).Cards)
            .Concat(PileType.Hand.GetPile(ctx.Player).Cards)
            .Where(c => c is SpellNode && !ReferenceEquals(c, spellNode))
            .ToList();
        Assert.AreEqual(2, clones.Count, "SpellNode should spawn 2 clones.");
        Assert.IsTrue(clones.All(c => c.Enchantment is Swift { Status: EnchantmentStatus.Normal }),
            "SpellNode clones should retain active Swift enchantment as designed.");

        var upgraded = await ctx.AddCardToHand<SpellNode>();
        CardCmd.Upgrade(upgraded);
        Assert.AreEqual(4, upgraded.DynamicVars.Block.IntValue, "Upgraded SpellNode+ should grant 4 Block.");
        var blockBeforeUpgrade = ctx.Player.Creature.Block;
        await ctx.PlayCard(upgraded);
        Assert.AreEqual(blockBeforeUpgrade + 4, ctx.Player.Creature.Block, "Playing upgraded SpellNode+ should grant exact 4 Block.");
    }

    [CardTest(typeof(Character.ShoreMagician))]
    public async Task SwiftAndSownIgnoreMagicPowerWhileSharpNimbleAdroitScale(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        await PowerCmd.Apply<MagicPower>(choice, ctx.Player.Creature, 3m, ctx.Player.Creature, null);

        var attackCard = await ctx.AddCardToHand<StrikeShoreMagician>();
        await ShoreMagicianCmd.EnchantCard<Sharp>(choice, ctx.Player, attackCard, 2, null);
        Assert.AreEqual(5, attackCard.Enchantment!.GetEffectiveAmount(), "Sharp should gain +3 from MagicPower.");

        var defendCard = await ctx.AddCardToHand<DefendShoreMagician>();
        await ShoreMagicianCmd.EnchantCard<Nimble>(choice, ctx.Player, defendCard, 2, null);
        Assert.AreEqual(5, defendCard.Enchantment!.GetEffectiveAmount(), "Nimble should gain +3 from MagicPower.");

        var swiftCard = await ctx.AddCardToHand<DefendShoreMagician>();
        await ShoreMagicianCmd.EnchantCard<Swift>(choice, ctx.Player, swiftCard, 2, null);
        Assert.AreEqual(2, swiftCard.Enchantment!.GetEffectiveAmount(), "Swift must NOT be increased by MagicPower.");

        var sownCard = await ctx.AddCardToHand<DefendShoreMagician>();
        await ShoreMagicianCmd.EnchantCard<Sown>(choice, ctx.Player, sownCard, 1, null);
        Assert.AreEqual(1, sownCard.Enchantment!.GetEffectiveAmount(), "Sown must NOT be increased by MagicPower.");
    }

    [CardTest(typeof(Character.ShoreMagician))]
    public async Task UndercurrentStrikeAt9999SharpDoesNotCrash(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var enemy = ctx.Combat.HittableEnemies.First();
        await CreatureCmd.SetMaxHp(enemy, 99999);
        await CreatureCmd.SetCurrentHp(enemy, 99999);

        var card = await ctx.AddCardToHand<UndercurrentStrike>();
        await ShoreMagicianCmd.EnchantCard<Sharp>(choice, ctx.Player, card, 9999, null);

        await ctx.PlayCard(card, enemy);
        Assert.AreEqual(9999, card.Enchantment!.Amount, "Sharp amount should remain capped at 9999 without throwing.");
    }

    [CardTest(typeof(Character.ShoreMagician))]
    public async Task ClearEnchantmentRevertsSteadyRetainKeyword(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        var strike = await ctx.AddCardToHand<StrikeShoreMagician>();
        Assert.IsTrue(!strike.Keywords.Contains(CardKeyword.Retain), "Precondition: Strike has no Retain.");

        await ShoreMagicianCmd.EnchantCard<Steady>(choice, ctx.Player, strike, 1, null);
        Assert.IsTrue(strike.Keywords.Contains(CardKeyword.Retain), "Steady should add Retain.");

        await ShoreMagicianCmd.ClearEnchantment(choice, ctx.Player, strike, null);
        Assert.IsTrue(strike.Enchantment == null, "Enchantment should be cleared.");
        Assert.IsTrue(!strike.Keywords.Contains(CardKeyword.Retain), "Clearing Steady must revert Retain.");
    }

    [CardTest(typeof(Character.ShoreMagician))]
    public async Task FreeEnchantedCardsOnlyDecrementsOnceOnGlamReplay(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();
        await PowerCmd.Apply<FreeEnchantedCardsPower>(choice, ctx.Player.Creature, 2m, ctx.Player.Creature, null);

        var defend = await ctx.AddCardToHand<DefendShoreMagician>();
        await ShoreMagicianCmd.EnchantCard<Glam>(choice, ctx.Player, defend, 1, null);

        // Simulate a non-auto card play with Glam (2 plays in one series).
        await defend.OnPlayWrapper(choice, null, false, new ResourceInfo
        {
            EnergySpent = 0,
            EnergyValue = 0,
            StarsSpent = 0,
            StarValue = 0
        });

        var remaining = ctx.Player.Creature.GetPowerAmount<FreeEnchantedCardsPower>();
        Assert.AreEqual(1, remaining, "Glam replay of 1 enchanted card should consume only 1 stack of FreeEnchantedCardsPower.");
    }

    [CardTest(typeof(Character.ShoreMagician))]
    public async Task SharedCautiousAndRetrieveWorkAndLocalize(TestContext ctx)
    {
        var choice = new BlockingPlayerChoiceContext();

        var cautiousTitle = ShoreMagicianKeywords.Cautious.GetTitle().GetFormattedText();
        var cautiousDesc = ShoreMagicianKeywords.Cautious.GetDescription().GetFormattedText();
        var retrieveTitle = ShoreMagicianKeywords.Retrieve.GetTitle().GetFormattedText();
        var retrieveDesc = ShoreMagicianKeywords.Retrieve.GetDescription().GetFormattedText();
        Assert.IsTrue(!string.IsNullOrEmpty(cautiousTitle) && !cautiousTitle.Contains("CAUTIOUS"),
            $"Cautious title unresolved: '{cautiousTitle}'.");
        Assert.IsTrue(!string.IsNullOrEmpty(cautiousDesc) && !cautiousDesc.Contains('{'),
            $"Cautious description unresolved: '{cautiousDesc}'.");
        Assert.IsTrue(!string.IsNullOrEmpty(retrieveTitle) && !retrieveTitle.Contains("RETRIEVE"),
            $"Retrieve title unresolved: '{retrieveTitle}'.");
        Assert.IsTrue(!string.IsNullOrEmpty(retrieveDesc) && !retrieveDesc.Contains('{'),
            $"Retrieve description unresolved: '{retrieveDesc}'.");

        await ctx.ClearHand();
        var c1 = await ctx.AddCardToHand<DefendShoreMagician>();
        var c2 = await ctx.AddCardToHand<DefendShoreMagician>();
        c1.EnergyCost.SetThisCombat(0, false);
        c2.EnergyCost.SetThisCombat(0, false);
        c1.AddKeyword(ShoreMagicianKeywords.Cautious);
        c2.AddKeyword(ShoreMagicianKeywords.Cautious);

        Assert.IsTrue(c1.CanPlay(), "First Cautious card on ShoreMagician should be playable.");
        await c1.OnPlayWrapper(choice, null, false, new ResourceInfo
        {
            EnergySpent = 0,
            EnergyValue = 0,
            StarsSpent = 0,
            StarValue = 0
        });
        Assert.IsTrue(!c2.CanPlay(), "Second Cautious card on ShoreMagician must be blocked in the same turn.");

        await ctx.ClearHand();
        var drawCards = PileType.Draw.GetPile(ctx.Player).Cards.ToList();
        if (drawCards.Count > 0)
            await CardPileCmd.Add(drawCards, PileType.Discard);
        var retrieveCard = await ctx.AddCardToDiscard<StrikeShoreMagician>();
        retrieveCard.AddKeyword(ShoreMagicianKeywords.Retrieve);

        await CardPileCmd.ShuffleIfNecessary(choice, ctx.Player);
        Assert.AreEqual(PileType.Hand, retrieveCard.Pile?.Type,
            "Retrieve card on ShoreMagician must move directly to hand upon shuffle.");
    }
}
