using BaseLib.Abstracts;
using BaseLib.Extensions;
using SpearGuard.Code.Extensions;

namespace SpearGuard.Code.Abstract;

public abstract class SpearGuardRelicModel : CustomRelicModel
{
    public sealed override string PackedIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath();

    protected sealed override string BigIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_big.png".BigRelicImagePath();

    protected sealed override string PackedIconOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicOutlineImagePath();
}
