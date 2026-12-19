using BaseLib.Abstracts;
using Godot;

namespace SpearGuard.Code.Character;

public sealed class SpearGuardCardPool : CustomCardPoolModel
{
    public override string Title => "spear_guard";

    // Heavy armored steel-teal / weathered bronze tone
    public override float H => 0.56f;
    public override float S => 0.18f;
    public override float V => 0.30f;

    public override Color DeckEntryCardColor => new(0.22f, 0.27f, 0.30f);
    public override Color ShaderColor => new(0.30f, 0.36f, 0.40f);

    public override bool IsColorless => false;

    public override string BigEnergyIconPath => "res://SpearGuard/images/character/energy_icon.png";
    public override string TextEnergyIconPath => "res://SpearGuard/images/character/text_energy_icon.png";
}
