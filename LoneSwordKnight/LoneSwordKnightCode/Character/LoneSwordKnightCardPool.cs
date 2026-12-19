using BaseLib.Abstracts;
using Godot;

namespace LoneSwordKnight.Code.Character;

public sealed class LoneSwordKnightCardPool : CustomCardPoolModel
{
    public override string Title => "lone_sword_knight";

    // Charcoal black (slightly grayish steel tone)
    public override float H => 0.60f;
    public override float S => 0.08f;
    public override float V => 0.24f;

    public override Color DeckEntryCardColor => new(0.18f, 0.19f, 0.21f);
    public override Color ShaderColor => new(0.24f, 0.26f, 0.29f);

    public override bool IsColorless => false;

    public override string BigEnergyIconPath => "res://LoneSwordKnight/images/character/energy_icon.png";
    public override string TextEnergyIconPath => "res://LoneSwordKnight/images/character/text_energy_icon.png";
}
