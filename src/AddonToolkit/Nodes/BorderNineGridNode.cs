using System.Numerics;

namespace AddonToolkit.Nodes;

/// <summary>
///     预设小队列表边框纹理的九宫格节点。
/// </summary>
public class BorderNineGridNode : NineGridNode
{
    public BorderNineGridNode()
    {
        TexturePath        = "ui/uld/PartyListTargetBase.tex";
        TextureCoordinates = Vector2.Zero;
        TextureSize        = new Vector2(64.0f, 64.0f);
        TopOffset          = 20;
        LeftOffset         = 20;
        RightOffset        = 20;
        BottomOffset       = 20;
        PartsRenderType    = 108;
    }
}
