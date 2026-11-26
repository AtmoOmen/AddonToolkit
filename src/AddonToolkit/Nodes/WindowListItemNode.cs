using AddonToolkit.Classes;
using AddonToolkit.Interfaces;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Nodes;

/// <summary>
///     在虚拟列表中显示游戏窗口的内部名称、标题及实例编号。
/// </summary>
public class WindowListItemNode : ListItemWithFocusNav<WindowListItemData>, IListItemNode
{
    private readonly RatioSplitNode layout;
    private readonly TextNode       name;
    private readonly TextNode       title;
    private readonly TextNode       identifier;

    /// <summary>
    ///     获取窗口列表项的高度。
    /// </summary>
    public static float ItemHeight => ROW_HEIGHT;

    /// <summary>
    ///     创建以名称和标题区分游戏窗口的列表项。
    /// </summary>
    public WindowListItemNode()
    {
        name = new TextNode
        {
            Height      = LINE_HEIGHT,
            TextFlags   = TextFlags.Ellipsis,
            TextColorID = 8
        };
        title = new TextNode
        {
            Height      = LINE_HEIGHT,
            TextFlags   = TextFlags.Ellipsis,
            FontSize    = 12,
            TextColorID = 3
        };
        identifier = new TextNode
        {
            TextFlags     = TextFlags.Ellipsis,
            AlignmentType = AlignmentType.Right,
            TextColorID   = 3
        };
        layout = new RatioSplitNode
        {
            Ratios         = CONTENT_RATIOS,
            ShowSeparators = false,
            InitialNodes =
            [
                new VerticalListNode
                {
                    FitWidth     = true,
                    InitialNodes = [name, title]
                },
                identifier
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

    /// <inheritdoc />
    protected override void SetNodeData(WindowListItemData itemData)
    {
        name.String       = itemData.Name;
        title.String      = itemData.Title;
        identifier.String = itemData.ID.ToString();
        name.TextColorID = itemData.IsVisible ?
                               VISIBLE_COLOR_ID :
                               HIDDEN_COLOR_ID;
    }

    #region 常量

    private const float ROW_HEIGHT       = 32;
    private const float LINE_HEIGHT      = 16;
    private const uint  VISIBLE_COLOR_ID = 8;
    private const uint  HIDDEN_COLOR_ID  = 3;

    private static readonly float[] CONTENT_RATIOS = [9, 1];

    #endregion
}
