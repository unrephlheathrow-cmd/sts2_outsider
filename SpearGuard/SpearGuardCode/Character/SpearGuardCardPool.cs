using BaseLib.Abstracts;
using Godot;

namespace SpearGuard.Code.Character;

public sealed class SpearGuardCardPool : CustomCardPoolModel
{
    public override string Title => "spear_guard";

    // Slightly grayish forged armor silver (盔甲银灰色) calibrated for STS2's YIQ hsv.gdshader
    public override float H => 0.59f;
    public override float S => 0.14f;
    public override float V => 1.42f;

    public override Color DeckEntryCardColor => new(0.62f, 0.66f, 0.72f);
    public override Color ShaderColor => new(0.62f, 0.66f, 0.72f);

    public override bool IsColorless => false;

    public override string BigEnergyIconPath => "res://SpearGuard/images/character/energy_icon.png";
    public override string TextEnergyIconPath => "res://SpearGuard/images/character/text_energy_icon.png";
}
