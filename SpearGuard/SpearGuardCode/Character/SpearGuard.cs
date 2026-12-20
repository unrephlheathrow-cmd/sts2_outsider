using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using SpearGuard.Code.Cards.Basic;
using SpearGuard.Code.Relics;

namespace SpearGuard.Code.Character;

public sealed class SpearGuard : PlaceholderCharacterModel
{
    public static readonly Color BronzeSteel = new(0.24f, 0.30f, 0.34f);

    public override Color NameColor => new(0.76f, 0.68f, 0.54f);
    public override Color EnergyLabelOutlineColor => new(0.14f, 0.16f, 0.18f);
    public override Color MapDrawingColor => new(0.36f, 0.42f, 0.46f);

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
