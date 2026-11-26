using AddonToolkit.Enums;

namespace AddonToolkit.Nodes;

/// <summary>
///     Specialization of image node to represent the black and white grid pattern that represents alpha transparency.
/// </summary>
public sealed class AlphaImageNode : ImGuiImageNode
{
    /// <summary>
    ///     Constructs a <see cref="AlphaImageNode" /> instance.
    /// </summary>
    public AlphaImageNode()
    {
        TexturePath = AddonToolkitLibrary.GetAssetPath("alpha_background.webp");
        WrapMode    = WrapMode.Tile;
    }
}
