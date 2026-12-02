using BaseLib.Abstracts;
using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace ShoreMagician.Code.Rewards;

public sealed class EnchantSharpReward : DeckEnchantmentRewardBase<Sharp>
{
    [CustomEnum]
    public static RewardType SharpEnchant;

    public EnchantSharpReward() : base(null!, 2)
    {
    }

    public EnchantSharpReward(Player player, int amount = 2) : base(player, amount)
    {
    }

    protected override RewardType RewardType => SharpEnchant;
    protected override string DescriptionKey => "SHOREMAGICIAN-COMBAT_REWARD_ENCHANT_SHARP";
    protected override string SelectionPromptKey => "SHOREMAGICIAN-WATER_MILL.selectionScreenPrompt";

    public override CreateRewardFromSave<CustomReward> DeserializeMethod => CreateFromSerializable;

    public static CustomReward CreateFromSerializable(SerializableReward save, Player player) =>
        new EnchantSharpReward(player, save.GoldAmount > 0 ? save.GoldAmount : 2);
}
