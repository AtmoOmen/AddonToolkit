using System.Numerics;
using Dalamud.Interface;

namespace AddonToolkit.Nodes;

/// <summary>
///     以纯色填充显示的图像节点。
/// </summary>
public unsafe class ColorImageNode : ImageNode
{
    public ColorImageNode()
    {
        EnsureCurrentPart();
        FitTexture = true;
    }

    public new Vector4 Color
    {
        get => new(AddColor.X, AddColor.Y, AddColor.Z, ResNode->Color.A / 255.0f);
        set
        {
            ResNode->Color = new Vector4(0.0f, 0.0f, 0.0f, value.W).ToByteColor();
            AddColor       = value.ToVector3();
        }
    }

    public new ColorHelpers.HsvaColor ColorHsva
    {
        get => ColorHelpers.RgbaToHsv(Color);
        set => Color = ColorHelpers.HsvToRgb(value);
    }
}
