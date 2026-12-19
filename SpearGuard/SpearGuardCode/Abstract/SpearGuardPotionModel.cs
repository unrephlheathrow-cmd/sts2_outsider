using BaseLib.Abstracts;
using BaseLib.Extensions;
using SpearGuard.Code.Extensions;

namespace SpearGuard.Code.Abstract;

public abstract class SpearGuardPotionModel : CustomPotionModel
{
    public sealed override string CustomPackedImagePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();

    public sealed override string CustomPackedOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".PotionOutlineImagePath();
}
