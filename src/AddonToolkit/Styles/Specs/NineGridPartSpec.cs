using System.Numerics;
using AddonToolkit.Classes;

namespace AddonToolkit.Styles.Specs;

/// <summary>描述多图九宫格中的单个切片项。</summary>
public readonly record struct NineGridPartSpec
(
    string      TexturePath,
    Vector2     Coordinates,
    Vector2     Size,
    ULDPartRef? ULDPart = null
)
{
    /// <summary>构造引用界面布局部件的切片项。</summary>
    public static NineGridPartSpec FromULD
    (
        string uldPath,
        uint   partListID,
        uint   partID,
        bool   resolveTheme = true
    ) =>
        new
        (
            string.Empty,
            Vector2.Zero,
            Vector2.Zero,
            new ULDPartRef(uldPath, partListID, partID, resolveTheme)
        );

    /// <summary>将切片项转换为原生部件。</summary>
    public Part? ToPart
    (
        uint id = 0
    )
    {
        if (ULDPart is { } uldPart)
            return Part.FromULD(uldPart.ULDPath, uldPart.PartListID, uldPart.PartID, id, uldPart.ResolveTheme);

        return new Part
        {
            ID                 = id,
            TexturePath        = TexturePath,
            TextureCoordinates = Coordinates,
            Size               = Size
        };
    }
}
