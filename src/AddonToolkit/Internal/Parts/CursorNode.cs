using System.Numerics;
using AddonToolkit.Enums;
using AddonToolkit.Nodes;
using AddonToolkit.Timelines;

namespace AddonToolkit.Internal.Parts;

internal sealed class CursorNode : ResNode
{
    public CursorNode()
    {
        CursorImageNode = new ImageNode
        {
            NodeID             = 3,
            TexturePath        = "ui/uld/TextInputA.tex",
            Size               = new Vector2(4.0f,  24.0f),
            TextureCoordinates = new Vector2(68.0f, 0.0f),
            TextureSize        = new Vector2(4.0f,  24.0f),
            WrapMode           = WrapMode.Tile
        };
        CursorImageNode.AttachNode(this);

        CursorImageNode.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1, 8)
                .AddEmptyFrame(1)
                .EndFrameSet()
                .Build()
        );

        Timeline?.PlayAnimation(101);
    }

    public ImageNode CursorImageNode { get; }
}
