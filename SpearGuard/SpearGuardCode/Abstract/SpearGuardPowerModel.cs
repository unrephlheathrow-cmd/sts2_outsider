using BaseLib.Abstracts;
using BaseLib.Extensions;
using SpearGuard.Code.Extensions;

namespace SpearGuard.Code.Abstract;

public abstract class SpearGuardPowerModel : CustomPowerModel
{
    public sealed override string CustomPackedIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();

    public sealed override string CustomBigIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_big.png".BigPowerImagePath();
}
