using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Cards.Token;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace LoneSwordKnight.Code.Relics;

/// <summary>
/// 石灰袋（罕见）：每场战斗首次对意图为攻击的敌人打出牌后，将一张“破绽”加入手牌。
/// </summary>
[Pool(typeof(LoneSwordKnightRelicPool))]
public sealed class LimePouch : LoneSwordRelicModel
{
    private bool _triggeredThisCombat;
    private CardModel? _pendingTriggerCard;

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromCard<Flaw>()];

    public override Task BeforeCombatStart()
    {
        _triggeredThisCombat = false;
        _pendingTriggerCard = null;
        Status = RelicStatus.Active;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _triggeredThisCombat = false;
        _pendingTriggerCard = null;
        Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (_triggeredThisCombat || _pendingTriggerCard != null || cardPlay.Card.Owner != Owner)
            return Task.CompletedTask;

        var targetsAttacking = cardPlay.Target.IntendsToAttack()
            || (cardPlay.Card.TargetType == TargetType.AllEnemies
                && Owner.GetAllOpponents().Any(e => e.IntendsToAttack()));

        if (targetsAttacking)
            _pendingTriggerCard = cardPlay.Card;

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (_triggeredThisCombat || !ReferenceEquals(_pendingTriggerCard, cardPlay.Card) || cardPlay.Card.Owner != Owner)
            return;

        _pendingTriggerCard = null;
        _triggeredThisCombat = true;
        Status = RelicStatus.Normal;
        Flash();

        if (Owner.Creature.CombatState is { } cs && !CombatManager.Instance.IsOverOrEnding)
        {
            var flaw = cs.CreateCard<Flaw>(Owner);
            await CardPileCmd.AddGeneratedCardToCombat(flaw, PileType.Hand, Owner, CardPilePosition.Bottom);
        }
    }
}
