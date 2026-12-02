using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Rooms;
using ShoreMagician.Code.Abstract;
using ShoreMagician.Code.Character;
using ShoreMagician.Code.Rewards;

namespace ShoreMagician.Code.Cards.Common;

[Pool(typeof(ShoreMagicianCardPool))]
public sealed class WaterMill : ShoreMagicianCardModel
{
    public override bool CanBeGeneratedInCombat => false;

    public WaterMill() : base(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithDamage(14, 5);
        WithVar("SharpAmount", 2);
        WithTips(e =>
        [
            HoverTipFactory.Static(StaticHoverTip.Fatal),
            ..HoverTipFactory.FromEnchantment<Sharp>(e.DynamicVars["SharpAmount"].IntValue)
        ]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var target = cardPlay.Target;
        var shouldTriggerFatal = target != null && target.Powers.All(p => p.ShouldOwnerDeathTriggerFatal());
        var combatRoom = CombatState?.RunState.CurrentRoom as CombatRoom;

        var command = await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_heavy_blunt")
            .Execute(choiceContext);

        if (shouldTriggerFatal && command.Results.SelectMany(r => r).Any(r => r.WasTargetKilled) && combatRoom != null)
            combatRoom.AddExtraReward(Owner, new EnchantSharpReward(Owner, DynamicVars["SharpAmount"].IntValue));
    }
}
