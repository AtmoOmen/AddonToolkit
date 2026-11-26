using System.Numerics;
using AddonToolkit.Enums;
using AddonToolkit.Interfaces;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Nodes;

/// <summary>
///     为带图标、名称、附加信息和编号的数据提供可复用的虚拟列表项布局。
/// </summary>
/// <typeparam name="T">列表项表示的数据类型。</typeparam>
public abstract class IconListItemNode<T> : ListItemWithFocusNav<T>, IListItemNode
{
    private readonly HorizontalListNode layout;

    protected readonly IconImageNode IconNode;
    protected readonly TextNode      LabelTextNode;
    protected readonly TextNode      SubLabelTextNode;
    protected readonly TextNode      IDTextNode;

    /// <summary>
    ///     获取带图标列表项的高度。
    /// </summary>
    public static float ItemHeight => ROW_HEIGHT;

    protected IconListItemNode()
    {
        IconNode = new IconImageNode
        {
            Size       = new Vector2(ICON_SIZE),
            FitTexture = true
        };
        LabelTextNode = new TextNode
        {
            Height        = LINE_HEIGHT,
            TextFlags     = TextFlags.Ellipsis,
            AlignmentType = AlignmentType.BottomLeft,
            TextColorID   = 8
        };
        SubLabelTextNode = new TextNode
        {
            Height        = LINE_HEIGHT,
            FontSize      = 12,
            TextFlags     = TextFlags.Ellipsis,
            AlignmentType = AlignmentType.TopLeft,
            TextColorID   = 3
        };
        IDTextNode = new TextNode
        {
            FontSize      = 10,
            TextFlags     = TextFlags.Ellipsis,
            AlignmentType = AlignmentType.Right,
            TextColorID   = 3
        };

        layout = new HorizontalListNode
        {
            FitHeight   = true,
            ItemSpacing = CONTENT_SPACING,
            InitialNodes =
            [
                IconNode,
                new RatioSplitNode
                {
                    LayoutFill     = LayoutFill.Horizontal,
                    Ratios         = [NAME_RATIO, ID_RATIO],
                    ShowSeparators = false,
                    InitialNodes =
                    [
                        new VerticalListNode
                        {
                            FitWidth     = true,
                            InitialNodes = [LabelTextNode, SubLabelTextNode]
                        },
                        IDTextNode
                    ]
                }
            ]
        };
        layout.AttachNode(this);
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();
        layout.Size = Size;
    }

    #region 常量

    private const float ROW_HEIGHT      = 32;
    private const float ICON_SIZE       = 28;
    private const float LINE_HEIGHT     = 16;
    private const float CONTENT_SPACING = 4;

    private const float NAME_RATIO = 9;
    private const float ID_RATIO   = 1;

    #endregion
}
