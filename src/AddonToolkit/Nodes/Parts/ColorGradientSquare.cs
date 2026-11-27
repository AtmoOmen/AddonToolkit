using System.Numerics;
using AddonToolkit.Classes;
using Dalamud.Interface;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Nodes;

/// <summary>
///     Square texture node representing a triple color gradient for use in <see cref="Addons.ColorPickerAddon" />.
///     Not intended for external use.
/// </summary>
public class ColorGradientSquare : LayerLayoutNode
{
    /// <summary>
    ///     Constructs a new <see cref="ColorGradientSquare" />
    /// </summary>
    public ColorGradientSquare()
    {
        using var scope = SuspendLayout();

        WhiteGradientNode = new ImGuiImageNode
        {
            TexturePath = AddonToolkitLibrary.GetAssetPath("HorizontalGradient_WhiteToAlpha.webp"),
            FitTexture  = true
        };
        AddNode(WhiteGradientNode);

        ColorGradientNode = new ImGuiImageNode
        {
            TexturePath    = AddonToolkitLibrary.GetAssetPath("HorizontalGradient_WhiteToAlpha.webp"),
            FitTexture     = true,
            ImageNodeFlags = ImageNodeFlags.FlipH
        };
        AddNode(ColorGradientNode);

        BlackGradientNode = new ImGuiImageNode
        {
            TexturePath = AddonToolkitLibrary.GetAssetPath("VerticalGradient_AlphaToBlack.webp"),
            FitTexture  = true
        };
        AddNode(BlackGradientNode);

        ColorDotNode = new ImGuiImageNode
        {
            TexturePath = AddonToolkitLibrary.GetAssetPath("color_select_dot.webp"),
            FitTexture  = true,
            Size        = new Vector2(16.0f, 16.0f),
            Origin      = new Vector2(8.0f,  8.0f)
        };
        AddNode
        (
            ColorDotNode,
            new LayoutItemOptions
            {
                IgnoreLayout = true
            }
        );
    }

    /// <summary>
    ///     Not intended for public use, but it's here if you absolutely need it.
    /// </summary>
    public ImGuiImageNode WhiteGradientNode { get; }

    /// <summary>
    ///     Not intended for public use, but it's here if you absolutely need it.
    /// </summary>
    public ImGuiImageNode ColorGradientNode { get; }

    /// <summary>
    ///     Not intended for public use, but it's here if you absolutely need it.
    /// </summary>
    public ImGuiImageNode BlackGradientNode { get; }

    /// <summary>
    ///     Not intended for public use, but it's here if you absolutely need it.
    /// </summary>
    public ImGuiImageNode ColorDotNode { get; }

    /// <summary>
    ///     Gets or sets the color for this node.
    /// </summary>
    public override ColorHelpers.HsvaColor MultiplyColorHsva
    {
        get => ColorGradientNode.MultiplyColorHsva;
        set => ColorGradientNode.MultiplyColorHsva = value;
    }

    /// <summary>
    ///     Gets or sets the position of the circle indicator node.
    /// </summary>
    public Vector2 ColorDotPosition
    {
        get => ColorDotNode.Position + ColorDotNode.Origin;
        set => ColorDotNode.Position = value - ColorDotNode.Origin;
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();

        Origin                = Size / 2.0f;
        ColorDotNode.Position = new Vector2(Width, 0.0f) - ColorDotNode.Origin;
    }
}
