using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using ShoreMagician.Code.Abstract;
using ShoreMagician.Code.Character;
using ShoreMagician.Code.Commands;
using ShoreMagician.Code.Extensions;
using ShoreMagician.Code.Powers;

namespace ShoreMagician.Code.Cards.Uncommon;

[Pool(typeof(ShoreMagicianCardPool))]
public sealed class Trigger : ShoreMagicianCardModel
{
    public Trigger() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithDamage(7, 0);
        WithPower<MagicPower>(1, 0, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        static bool HasStripEffects(CardModel c, CardModel self) =>
            c != self && (c.Enchantment != null || c.IsUpgraded);

        CardModel? targetCard;
        if (IsUpgraded)
        {
            targetCard = await CommonActions.SelectSingleCard(
                this,
                SelectionScreenPrompt,
                choiceContext,
                PileType.Hand,
                c => HasStripEffects(c, this));
        }
        else
        {
            var candidates = Owner.GetHand().Where(c => HasStripEffects(c, this)).ToList();
            targetCard = candidates.Count > 0
                ? Owner.RunState.Rng.CombatCardGeneration.NextItem(candidates)
                : null;
        }

        if (targetCard == null)
            return;

        var stripped = false;
        if (targetCard.Enchantment != null)
        {
            if (await ShoreMagicianCmd.ClearEnchantment(choiceContext, Owner, targetCard, this))
                stripped = true;
        }

        var upgradeLevels = targetCard.CurrentUpgradeLevel;
        for (var i = 0; i < upgradeLevels && targetCard.IsUpgraded && !CombatManager.Instance.IsEnding; i++)
        {
            CardCmd.Downgrade(targetCard);
            stripped = true;
        }

        if (stripped)
            await CommonActions.ApplySelf<MagicPower>(choiceContext, this);
    }
}
