using BaseLib.Abstracts;
using Godot;

namespace SpearGuard.Code.Character;

public sealed class SpearGuardPotionPool : CustomPotionPoolModel
{
    public override string EnergyColorName => "spear_guard";
    public override Color LabOutlineColor => SpearGuard.BronzeSteel;
    public override string? BigEnergyIconPath => "res://SpearGuard/images/character/energy_icon.png";
    public override string? TextEnergyIconPath => "res://SpearGuard/images/character/text_energy_icon.png";
}
