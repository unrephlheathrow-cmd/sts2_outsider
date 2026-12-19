using BaseLib.Abstracts;
using Godot;

namespace LoneSwordKnight.Code.Character;

public sealed class LoneSwordKnightRelicPool : CustomRelicPoolModel
{
    public override string EnergyColorName => "lone_sword_knight";
    public override Color LabOutlineColor => new(0.18f, 0.19f, 0.21f);
    public override string? BigEnergyIconPath => "res://LoneSwordKnight/images/character/energy_icon.png";
    public override string? TextEnergyIconPath => "res://LoneSwordKnight/images/character/text_energy_icon.png";
}
