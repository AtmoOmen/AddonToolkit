using AddonToolkit.Classes;
using AddonToolkit.Enums;
using AddonToolkit.Nodes.Simplified;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Text.ReadOnly;

namespace AddonToolkit.Nodes;

/// <summary>
///     使用游戏原生菱形分隔条纹理的列表分组标题，按节点宽度自动调整背景和文本区域。
/// </summary>
public sealed class ListGroupHeaderNode : OverlayLayoutNode
{
    /// <summary>
    ///     创建与家具管理界面分组标题一致的节点，默认高度为 24 像素。
    /// </summary>
    public ListGroupHeaderNode()
    {
        var background = new SimpleNineGridNode
        {
            TexturePath        = TEXTURE_PATH,
            TextureCoordinates = new(0, 0),
            TextureSize        = new(424, HEADER_HEIGHT),
            LeftOffset         = 25,
            RightOffset        = 20
        };
        AddNode(background);

        Label = new TextNode
        {
            Height             = 21,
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
                Margin        = new LayoutEdges(22, 1, 12, 0),
                VerticalAlign = LayoutAlignment.Start
            }
        );

        Size = new(288, HEADER_HEIGHT);
    }

    /// <summary>
    ///     获取标题文本节点，可用于调整字体、颜色、描边和文本提示。
    /// </summary>
    public TextNode Label { get; }

    /// <summary>
    ///     获取或设置标题的原生富文本；设置后同步重新计算文本布局。
    /// </summary>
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
    private const float  HEADER_HEIGHT = 24;
    private const uint   HEADER_COLOR  = 7;

    #endregion
}
