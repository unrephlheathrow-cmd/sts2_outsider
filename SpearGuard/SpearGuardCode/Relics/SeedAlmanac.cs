using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Runs;
using SpearGuard.Code.Abstract;
using SpearGuard.Code.Character;

namespace SpearGuard.Code.Relics;

/// <summary>
/// 种子图鉴（罕见）：战斗奖励增加 1 张愚者的牌；你始终视为拥有“哇”旋律（由 RelicMechanicsPatch 生效）。
/// </summary>
[Pool(typeof(SpearGuardRelicPool))]
public sealed class SeedAlmanac : SpearGuardRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.Static(StaticHoverTip.WahMelody)];

    public override bool TryModifyCardRewardOptions(
        Player player,
        List<CardCreationResult> cardRewardOptions,
        CardCreationOptions creationOptions)
    {
        if (player != Owner
            || creationOptions.Source != CardCreationSource.Encounter
            || creationOptions.Flags.HasFlag(CardCreationFlags.NoModifyHooks)
            || creationOptions.Flags.HasFlag(CardCreationFlags.NoCardPoolModifications))
            return false;

        var foolOptions = new CardCreationOptions(
                [ModelDb.CardPool<FoolCardPool>()],
                CardCreationSource.Other,
                creationOptions.RarityOdds,
                null)
            .WithFlags(CardCreationFlags.NoModifyHooks | CardCreationFlags.NoCardPoolModifications);

        var extra = CardFactory.CreateForReward(player, 1, foolOptions).FirstOrDefault();
        if (extra == null)
            return false;

        var result = new CardCreationResult(extra.Card);
        result.ModifyCard(extra.Card, this);
        cardRewardOptions.Add(result);
        return true;
    }
}
