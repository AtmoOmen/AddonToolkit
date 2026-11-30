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
        var backgroundNode = new NineGridNode
        {
            LeftOffset  = 25.0f,
            RightOffset = 20.0f
        };
        backgroundNode.TryLoadUldPart(JOURNAL_ULD, JOURNAL_SEPARATOR_PART_LIST, 0);
        BackgroundNode = backgroundNode;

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

    private const string JOURNAL_ULD                 = "ui/uld/Journal.uld";
    private const uint   JOURNAL_SEPARATOR_PART_LIST = 18;
    private const float  HEADER_HEIGHT               = 24.0f;
    private const uint   HEADER_COLOR                = 7;

    #endregion
}
