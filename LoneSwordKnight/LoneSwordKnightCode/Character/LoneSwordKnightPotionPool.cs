using BaseLib.Abstracts;
using Godot;

namespace LoneSwordKnight.Code.Character;

public sealed class LoneSwordKnightPotionPool : CustomPotionPoolModel
{
    public override string EnergyColorName => "lone_sword_knight";
    public override Color LabOutlineColor => LoneSwordKnight.CharcoalBlack;
    public override string? BigEnergyIconPath => "res://LoneSwordKnight/images/character/energy_icon.png";
    public override string? TextEnergyIconPath => "res://LoneSwordKnight/images/character/text_energy_icon.png";
}
