using BaseLib.Abstracts;
using BaseLib.Extensions;
using LoneSwordKnight.Code.Extensions;

namespace LoneSwordKnight.Code.Abstract;

public abstract class LoneSwordPowerModel : CustomPowerModel
{
    public sealed override string CustomPackedIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();

    public sealed override string CustomBigIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_big.png".BigPowerImagePath();
}
