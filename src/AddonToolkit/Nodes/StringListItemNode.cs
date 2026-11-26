using AddonToolkit.Enums;
using AddonToolkit.Interfaces;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Nodes;

/// <summary>
///     在虚拟列表中显示单行字符串。
/// </summary>
public class StringListItemNode : ListItemWithFocusNav<string>, IListItemNode
{
    private readonly HorizontalListNode layout;
    private readonly TextNode           label;

    /// <summary>
    ///     获取字符串列表项的高度。
    /// </summary>
    public static float ItemHeight => ROW_HEIGHT;

    /// <summary>
    ///     创建支持省略显示的字符串列表项。
    /// </summary>
    public StringListItemNode()
    {
        label = new TextNode
        {
            LayoutFill    = LayoutFill.Horizontal,
            TextFlags     = TextFlags.Ellipsis,
            AlignmentType = AlignmentType.Left,
            TextColorID   = 8
        };

        layout = new HorizontalListNode
        {
            FitHeight    = true,
            InitialNodes = [label]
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
    protected override void SetNodeData(string itemData)
        => label.String = itemData;

    #region 常量

    private const float ROW_HEIGHT = 28;

    #endregion
}
