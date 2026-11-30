using System.Numerics;
using AddonToolkit.Classes;
using AddonToolkit.Enums;
using AddonToolkit.Nodes;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Styles.Specs;

/// <summary>描述单张纹理切片的资源路径、坐标、尺寸与绘制模式。</summary>
public readonly record struct TextureSlice
(
    string      TexturePath,
    Vector2     Coordinates,
    Vector2     Size,
    WrapMode    WrapMode = WrapMode.Stretch,
    bool        FlipH    = false,
    bool        FlipV    = false,
    UldPartRef? ULDPart  = null
)
{
    /// <summary>构造引用界面布局部件的纹理切片。</summary>
    public static TextureSlice FromULD
    (
        string   uldPath,
        uint     partListID,
        uint     partID,
        WrapMode wrapMode     = WrapMode.Stretch,
        bool     flipH        = false,
        bool     flipV        = false,
        bool     resolveTheme = true
    ) =>
        new
        (
            string.Empty,
            Vector2.Zero,
            Vector2.Zero,
            wrapMode,
            flipH,
            flipV,
            new UldPartRef(uldPath, partListID, partID, resolveTheme)
        );

    /// <summary>将切片应用到图像节点。</summary>
    public void ApplyTo(ImageNode node)
    {
        var flags = node.ImageNodeFlags & ~(ImageNodeFlags.AutoFit | ImageNodeFlags.FlipH | ImageNodeFlags.FlipV);
        if (FlipH)
            flags |= ImageNodeFlags.FlipH;

        if (FlipV)
            flags |= ImageNodeFlags.FlipV;

        if (ULDPart is { } uldPart)
            node.TryLoadULDPart(uldPart.ULDPath, uldPart.PartListID, uldPart.PartID, uldPart.ResolveTheme);
        else
        {
            node.TexturePath        = TexturePath;
            node.TextureCoordinates = Coordinates;
            node.TextureSize        = Size;
        }

        node.WrapMode       = WrapMode;
        node.ImageNodeFlags = flags;
    }

    /// <summary>将切片转换为原生部件。</summary>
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
