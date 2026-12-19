using BaseLib.Utils;
using Godot;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Cards.Token;
using LoneSwordKnight.Code.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace LoneSwordKnight.Code.Potions;

/// <summary>
/// 明目药膏（普通）：将1张破绽加入你的手牌。
/// </summary>
[Pool(typeof(LoneSwordKnightPotionPool))]
public sealed class EyeOintmentPotion : LoneSwordPotionModel
{
    private static readonly Color GoldSplash = new(0.95f, 0.78f, 0.25f);

    public override PotionRarity Rarity => PotionRarity.Common;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(1)
    ];

    public override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<Flaw>()
    ];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        NCombatRoom.Instance?.PlaySplashVfx(Owner.Creature, GoldSplash);

        if (Owner.Creature.CombatState is not { } cs)
            return;

        var count = DynamicVars.Cards.IntValue;
        for (var i = 0; i < count; i++)
        {
            var flaw = cs.CreateCard<Flaw>(Owner);
            await CardPileCmd.AddGeneratedCardToCombat(flaw, PileType.Hand, Owner, CardPilePosition.Bottom);
        }
    }
}
