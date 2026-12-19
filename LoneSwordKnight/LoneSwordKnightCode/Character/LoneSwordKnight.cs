using BaseLib.Abstracts;
using Godot;
using LoneSwordKnight.Code.Cards.Basic;
using LoneSwordKnight.Code.Relics;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;

namespace LoneSwordKnight.Code.Character;

public sealed class LoneSwordKnight : PlaceholderCharacterModel
{
    public static readonly Color CharcoalBlack = new(0.16f, 0.17f, 0.19f);

    public override Color NameColor => new(0.78f, 0.81f, 0.85f);
    public override Color EnergyLabelOutlineColor => CharcoalBlack;
    public override Color MapDrawingColor => new(0.28f, 0.30f, 0.34f);

    public override CharacterGender Gender => CharacterGender.Masculine;
    protected override CharacterModel? UnlocksAfterRunAs => null;

    public override int StartingHp => 75;
    public override int StartingGold => 99;
    public override float AttackAnimDelay => 0.12f;
    public override float CastAnimDelay => 0.20f;

    public override string CustomVisualPath => "res://LoneSwordKnight/scenes/lone_sword_knight.tscn";
    public override string CustomCharacterSelectBg => "res://LoneSwordKnight/scenes/char_select_bg.tscn";
    public override string CustomCharacterSelectIconPath => "res://LoneSwordKnight/images/character/char_select_icon.png";
    public override string CustomCharacterSelectLockedIconPath => "res://LoneSwordKnight/images/character/char_select_locked.png";
    public override string CustomIconPath => "res://LoneSwordKnight/scenes/char_icon.tscn";
    public override string CustomIconTexturePath => "res://LoneSwordKnight/images/character/char_icon.png";
    public override string CustomIconOutlineTexturePath => "res://LoneSwordKnight/images/character/char_icon_outline.png";
    public override string CustomEnergyCounterPath => "res://LoneSwordKnight/scenes/energy_counter.tscn";
    public override string CustomMapMarkerPath => "res://LoneSwordKnight/images/character/map_marker.png";
    public override string CharacterTransitionSfx => "event:/sfx/ui/wipe_ironclad";

    public override CardPoolModel CardPool => ModelDb.CardPool<LoneSwordKnightCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<LoneSwordKnightRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<LoneSwordKnightPotionPool>();

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeLoneSword>(),
        ModelDb.Card<StrikeLoneSword>(),
        ModelDb.Card<StrikeLoneSword>(),
        ModelDb.Card<StrikeLoneSword>(),
        ModelDb.Card<StrikeLoneSword>(),
        ModelDb.Card<DefendLoneSword>(),
        ModelDb.Card<DefendLoneSword>(),
        ModelDb.Card<DefendLoneSword>(),
        ModelDb.Card<DefendLoneSword>(),
        ModelDb.Card<DefendLoneSword>(),
        ModelDb.Card<DirectThrust>(),
        ModelDb.Card<SwordFlourish>(),
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<LionCrest>()
    ];

    public override List<string> GetArchitectAttackVfx() =>
    [
        "vfx/vfx_attack_slash",
        "vfx/vfx_heavy_blunt",
        "vfx/vfx_attack_slash",
        "vfx/vfx_bloody_impact",
        "vfx/vfx_attack_slash"
    ];
}
