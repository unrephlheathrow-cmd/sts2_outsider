using BaseLib.Abstracts;
using Godot;

namespace SpearGuard.Code.Character;

public sealed class SpearGuardRelicPool : CustomRelicPoolModel
{
    public override string EnergyColorName => "spear_guard";
    public override Color LabOutlineColor => new(0.22f, 0.27f, 0.30f);
    public override string? BigEnergyIconPath => "res://SpearGuard/images/character/energy_icon.png";
    public override string? TextEnergyIconPath => "res://SpearGuard/images/character/text_energy_icon.png";
}
