using System.Numerics;
using AddonToolkit.Classes;
using Dalamud.Interface;
using AddonToolkit.Enums;

namespace AddonToolkit.Nodes;

/// <summary>
///     Square Image Node with Alpha background texture to represent a color.
/// </summary>
public class ColorSquareNode : LayerLayoutNode
{
    /// <summary>
    ///     Constructs a <see cref="ColorSquareNode" /> instance.
    /// </summary>
    public ColorSquareNode()
    {
        using var scope = SuspendLayout();

        SelectedColorPreviewBorderNode = new ColorImageNode
        {
            Color = KnownColor.White.Vector()
        };
        AddNode
        (
            SelectedColorPreviewBorderNode,
            new LayoutItemOptions
            {
                Margin = 2.0f
            }
        );

        AlphaLayerPreviewNode = new ImGuiImageNode
        {
            TexturePath = AddonToolkitLibrary.GetAssetPath("alpha_background.webp"),
            WrapMode    = WrapMode.Tile
        };
        AddNode
        (
            AlphaLayerPreviewNode,
            new LayoutItemOptions
            {
                Margin = 3.0f
            }
        );

        SelectedColorPreviewNode = new ColorImageNode
        {
            Color = new Vector4(1.0f, 0.0f, 0.0f, 1.0f)
        };
        AddNode
        (
            SelectedColorPreviewNode,
            new LayoutItemOptions
            {
                Margin = 3.0f
            }
        );
    }

    /// <summary>
    ///     Not intended for public use, but it's here if you absolutely need it.
    /// </summary>
    public ColorImageNode SelectedColorPreviewNode { get; }

    /// <summary>
    ///     Not intended for public use, but it's here if you absolutely need it.
    /// </summary>
    public ImGuiImageNode AlphaLayerPreviewNode { get; }

    /// <summary>
    ///     Not intended for public use, but it's here if you absolutely need it.
    /// </summary>
    public ColorImageNode SelectedColorPreviewBorderNode { get; }

    /// <summary>
    ///     Gets or sets the displayed color as RGBA.
    /// </summary>
    /// <remarks>
    ///     Expects values between 0.0f and 1.0f.
    /// </remarks>
    public override Vector4 Color
    {
        get => SelectedColorPreviewNode.Color;
        set => SelectedColorPreviewNode.Color = value;
    }

    /// <summary>
    ///     Gets or sets the displayed color as HSVA.
    /// </summary>
    public override ColorHelpers.HsvaColor ColorHsva
    {
        get => SelectedColorPreviewNode.ColorHsva;
        set => SelectedColorPreviewNode.ColorHsva = value;
    }
}
