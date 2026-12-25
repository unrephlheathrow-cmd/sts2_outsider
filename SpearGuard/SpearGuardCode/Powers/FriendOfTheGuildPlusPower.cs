using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;
using SpearGuard.Code.Keywords;

namespace SpearGuard.Code.Powers;

/// <summary>
/// 公会之友+：回合开始时，从 2 张随机连携牌中选择 1 张加入手牌，其获得奇巧。
/// </summary>
public sealed class FriendOfTheGuildPlusPower : SpearGuardPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(SpearGuardKeywords.Linked),
        HoverTipFactory.FromKeyword(CardKeyword.Sly)
    ];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner || !Owner.IsAlive || CombatManager.Instance.IsOverOrEnding || Amount <= 0)
            return;

        for (var i = 0; i < Amount; i++)
        {
            if (CombatManager.Instance.IsOverOrEnding)
                break;

            var pool = CardFactory.FilterForCombat(
                ModelDb.CardPool<SpearGuardCardPool>().AllCards
                    .Where(c => c.Keywords.Contains(SpearGuardKeywords.Linked) && c.Rarity != CardRarity.Ancient));
            var options = CardFactory.GetDistinctForCombat(
                player,
                pool,
                2,
                player.RunState.Rng.CombatCardGeneration).ToList();

            if (options.Count == 0)
                break;

            foreach (var opt in options)
                CardCmd.ApplyKeyword(opt, CardKeyword.Sly);

            Flash();
            var chosen = await CardSelectCmd.FromChooseACardScreen(choiceContext, options, player, canSkip: false);
            if (chosen != null)
                await CardPileCmd.AddGeneratedCardToCombat(chosen, PileType.Hand, player);
        }
    }
}
