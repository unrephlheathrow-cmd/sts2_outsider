using BaseLib.Abstracts;
using BaseLib.Extensions;
using LoneSwordKnight.Code.Extensions;

namespace LoneSwordKnight.Code.Abstract;

public abstract class LoneSwordPotionModel : CustomPotionModel
{
    public sealed override string CustomPackedImagePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();

    public sealed override string CustomPackedOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".PotionOutlineImagePath();

    public sealed override string CustomLargeImagePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_big.png".LargePotionImagePath();
}
