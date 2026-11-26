using AddonToolkit.Nodes.Simplified;
using WrapMode = AddonToolkit.Enums.WrapMode;

namespace AddonToolkit.Nodes;

public sealed class HorizontalDashedLineNode : SimpleImageNode
{
    public HorizontalDashedLineNode()
    {
        TexturePath        = "ui/uld/Lines.tex";
        TextureCoordinates = new(0f, 7f);
        TextureSize        = new(24f, 8f);
        WrapMode           = WrapMode.Tile;
    }
}
