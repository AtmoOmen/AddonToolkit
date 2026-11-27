using System.Numerics;
using AddonToolkit.Classes;
using AddonToolkit.Enums;
using AddonToolkit.Nodes;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Text.ReadOnly;

namespace AddonToolkit.Presets;

public sealed class ListGroupHeaderNode : LayerLayoutNode
{
    public ListGroupHeaderNode()
    {
        Padding = new LayoutEdges(22.0f, 1.0f, 12.0f, 0.0f);
        BackgroundNode = new NineGridNode
        {
            TexturePath        = TEXTURE_PATH,
            TextureCoordinates = Vector2.Zero,
            TextureSize        = new Vector2(424.0f, HEADER_HEIGHT),
            LeftOffset         = 25.0f,
            RightOffset        = 20.0f
        };

        Label = new TextNode
        {
            Height             = 21.0f,
            FontSize           = 12,
            LineSpacing        = 0,
            AlignmentType      = AlignmentType.Left,
            UseThemeEmboss     = false,
            TextFlags          = 0,
            TextColorID        = HEADER_COLOR,
            TextOutlineColorID = HEADER_COLOR
        };
        AddNode
        (
            Label,
            new LayoutItemOptions
            {
                VerticalAlign = LayoutAlignment.Start
            }
        );

        Size = new Vector2(288.0f, HEADER_HEIGHT);
    }

    public TextNode Label { get; }

    public ReadOnlySeString String
    {
        get => Label.String;
        set
        {
            Label.String = value;
            RecalculateLayout();
        }
    }

    #region 常量

    private const string TEXTURE_PATH  = "ui/uld/Journal_Separator.tex";
    private const float  HEADER_HEIGHT = 24.0f;
    private const uint   HEADER_COLOR  = 7;

    #endregion
}
