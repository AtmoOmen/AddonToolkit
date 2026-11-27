using System.Numerics;
using AddonToolkit.Enums;
using AddonToolkit.Nodes;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Styles.Specs;

/// <summary>描述单张纹理切片的资源路径、坐标、尺寸与绘制模式。</summary>
public readonly record struct TextureSlice
(
    string   TexturePath,
    Vector2  Coordinates,
    Vector2  Size,
    WrapMode WrapMode = WrapMode.Stretch,
    bool     FlipH    = false,
    bool     FlipV    = false
)
{
    /// <summary>将切片应用到图像节点。</summary>
    public void ApplyTo(ImageNode node)
    {
        node.TexturePath        = TexturePath;
        node.TextureCoordinates = Coordinates;
        node.TextureSize        = Size;
        node.WrapMode           = WrapMode;

        var flags = node.ImageNodeFlags & ~(ImageNodeFlags.AutoFit | ImageNodeFlags.FlipH | ImageNodeFlags.FlipV);
        if (FlipH)
            flags |= ImageNodeFlags.FlipH;

        if (FlipV)
            flags |= ImageNodeFlags.FlipV;

        node.ImageNodeFlags = flags;
    }
}
