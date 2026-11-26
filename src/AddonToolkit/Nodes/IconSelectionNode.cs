using System.Numerics;
using AddonToolkit.Classes;
using AddonToolkit.Enums;
using AddonToolkit.Interfaces;

namespace AddonToolkit.Nodes;

/// <summary>
///     通过预设图标按钮和整数编号输入选择图标，并同步显示选中图标的预览。
/// </summary>
public class IconSelectionNode : ResNode, IControllerNavigable
{
    private readonly FlexLayoutNode layout;
    private readonly FlexLayoutNode previewRow;

    /// <summary>
    ///     使用给定的图标编号创建预设按钮、预览和编号输入框。
    /// </summary>
    /// <param name="iconOptions">按显示顺序排列的预设图标编号。</param>
    public IconSelectionNode(IEnumerable<uint> iconOptions)
    {
        IconButtonListNode = new FlexLayoutNode
        {
            Orientation = LayoutOrientation.Horizontal
        };

        foreach (var iconID in iconOptions)
        {
            IconButtonListNode.AddNode
            (
                new IconButtonNode
                {
                    Size    = new Vector2(DEFAULT_ICON_SIZE),
                    IconId  = iconID,
                    OnClick = () => SelectIcon(iconID)
                }
            );
        }

        SelectedIconImageNode = new IconImageNode
        {
            FitTexture = true
        };
        IconIdInputNode = new NumericInputNode
        {
            Min           = 0,
            Max           = int.MaxValue,
            OnValueUpdate = value => SelectIcon((uint)value)
        };
        previewRow = new FlexLayoutNode
        {
            Orientation = LayoutOrientation.Horizontal,
            CrossAlign  = LayoutAlignment.Stretch,
            ItemSpacing = CONTENT_SPACING
        };
        previewRow.AddNode(SelectedIconImageNode);
        previewRow.AddNode(IconIdInputNode, LayoutItemOptions.FillWidth);

        layout = new FlexLayoutNode
        {
            Orientation  = LayoutOrientation.Vertical,
            CrossAlign   = LayoutAlignment.Stretch,
            ItemSpacing  = CONTENT_SPACING,
            InitialNodes = [IconButtonListNode, previewRow]
        };
        layout.AttachNode(this);
        Height = DEFAULT_HEIGHT;
    }

    /// <summary>
    ///     获取或设置当前图标编号，静默同步预览和输入框；超出整数输入范围的编号被钳制。
    /// </summary>
    public required uint SelectedIcon
    {
        get;
        set
        {
            IconIdInputNode.SetValueSilent(int.CreateSaturating(value));
            field                        = (uint)IconIdInputNode.Value;
            SelectedIconImageNode.IconId = field;
        }
    }

    /// <summary>
    ///     获取或设置通过按钮或编号输入选中不同图标后执行的回调。
    /// </summary>
    public Action<uint>? OnIconChanged { get; set; }

    /// <summary>
    ///     获取容纳预设图标按钮的水平布局。
    /// </summary>
    public FlexLayoutNode IconButtonListNode { get; }

    /// <summary>
    ///     获取显示当前选中图标的预览节点。
    /// </summary>
    public IconImageNode SelectedIconImageNode { get; }

    /// <summary>
    ///     获取用于手动输入图标编号的整数输入框。
    /// </summary>
    public NumericInputNode IconIdInputNode { get; }

    /// <inheritdoc />
    public int NavIndex
    {
        get;
        set
        {
            field = value;
            UpdateNavigation();
        }
    }

    /// <inheritdoc />
    public int NavUp
    {
        get;
        set
        {
            field = value;
            UpdateNavigation();
        }
    }

    /// <inheritdoc />
    public int NavDown
    {
        get;
        set
        {
            field = value;
            UpdateNavigation();
        }
    }

    /// <inheritdoc />
    public int NavLeft
    {
        get;
        set
        {
            field = value;
            UpdateNavigation();
        }
    }

    /// <inheritdoc />
    public int NavRight
    {
        get;
        set
        {
            field = value;
            UpdateNavigation();
        }
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();

        var iconSize = Math.Max(0, (Height - CONTENT_SPACING) / 2);
        IconButtonListNode.Height = iconSize;

        foreach (var node in IconButtonListNode.Nodes)
            node.Size = new Vector2(iconSize);

        SelectedIconImageNode.Size = new Vector2(iconSize);
        previewRow.Height          = iconSize;
        layout.Size                = Size;
        UpdateNavigation();
    }

    private void SelectIcon(uint iconID)
    {
        var previous = SelectedIcon;
        SelectedIcon = iconID;
        if (SelectedIcon != previous)
            OnIconChanged?.Invoke(SelectedIcon);
    }

    private void UpdateNavigation()
    {
        var buttons = IconButtonListNode.Nodes.OfType<IconButtonNode>().ToArray();
        var inputIndex = NavIndex == 0 ?
                             0 :
                             NavIndex + buttons.Length;
        IconIdInputNode.NavIndex = inputIndex;
        IconIdInputNode.NavUp = buttons.Length == 0 ?
                                    NavUp :
                                    NavIndex;
        IconIdInputNode.NavDown  = NavDown;
        IconIdInputNode.NavLeft  = NavLeft;
        IconIdInputNode.NavRight = NavRight;

        for (var index = 0; index < buttons.Length; index++)
        {
            var button = buttons[index];
            button.NavIndex = NavIndex == 0 ?
                                  0 :
                                  NavIndex + index;
            button.NavUp   = NavUp;
            button.NavDown = inputIndex;
            button.NavLeft = index == 0 ?
                                 NavLeft :
                                 button.NavIndex - 1;
            button.NavRight = index == buttons.Length - 1 ?
                                  NavRight :
                                  button.NavIndex + 1;
        }
    }

    #region 常量

    private const float DEFAULT_ICON_SIZE = 32;
    private const float CONTENT_SPACING   = 4;
    private const float DEFAULT_HEIGHT    = (DEFAULT_ICON_SIZE * 2) + CONTENT_SPACING;

    #endregion
}
