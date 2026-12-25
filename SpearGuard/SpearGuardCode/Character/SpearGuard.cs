using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Cards.Basic;
using SpearGuard.Code.Relics;

namespace SpearGuard.Code.Character;

public sealed class SpearGuard : PlaceholderCharacterModel
{
    public static readonly Color ArmorSilver = new(0.58f, 0.62f, 0.68f);

    public override Color NameColor => new(0.82f, 0.85f, 0.90f);
    public override Color EnergyLabelOutlineColor => new(0.18f, 0.21f, 0.26f);
    public override Color MapDrawingColor => new(0.60f, 0.65f, 0.72f);

    public override string CustomIconPath => "res://SpearGuard/scenes/char_icon.tscn";
    public override string CustomIconTexturePath => "res://SpearGuard/images/character/char_icon.png";
    public override string CustomIconOutlineTexturePath => "res://SpearGuard/images/character/char_icon_outline.png";
    public override string CustomEnergyCounterPath => "res://SpearGuard/scenes/energy_counter.tscn";
    public override string CustomMapMarkerPath => "res://SpearGuard/images/character/map_marker.png";

    public override CharacterGender Gender => CharacterGender.Masculine;
    protected override CharacterModel? UnlocksAfterRunAs => null;

    public override int StartingHp => 80;
    public override int StartingGold => 99;
    public override float AttackAnimDelay => 0.14f;
    public override float CastAnimDelay => 0.20f;

    public override CardPoolModel CardPool => ModelDb.CardPool<SpearGuardCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<SpearGuardRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<SpearGuardPotionPool>();

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeSpearGuard>(),
        ModelDb.Card<StrikeSpearGuard>(),
        ModelDb.Card<StrikeSpearGuard>(),
        ModelDb.Card<StrikeSpearGuard>(),
        ModelDb.Card<StrikeSpearGuard>(),
        ModelDb.Card<DefendSpearGuard>(),
        ModelDb.Card<DefendSpearGuard>(),
        ModelDb.Card<DefendSpearGuard>(),
        ModelDb.Card<DefendSpearGuard>(),
        ModelDb.Card<DefendSpearGuard>(),
        ModelDb.Card<SpearThrust>(),
        ModelDb.Card<Maintenance>(),
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<TarnishedMedal>()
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
