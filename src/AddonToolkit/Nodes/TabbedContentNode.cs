using AddonToolkit.BaseTypes;
using AddonToolkit.Classes;
using AddonToolkit.Enums;
using AddonToolkit.Interfaces;
using Lumina.Text.ReadOnly;

namespace AddonToolkit.Nodes;

/// <summary>
///     管理页签栏及其内容区域，每次仅显示当前选中页签对应的内容节点。
/// </summary>
public sealed class TabbedContentNode : ResNode, ILayoutUpdatable
{
    private readonly TabBarNode        tabBarNode;
    private readonly List<NodeBase>    contentNodes = [];
    private readonly OverlayLayoutNode contentContainer;
    private readonly FlexLayoutNode    layoutNode;

    /// <summary>
    ///     创建页签内容容器。
    /// </summary>
    public TabbedContentNode()
    {
        tabBarNode = new TabBarNode
        {
            Height = TAB_HEIGHT
        };

        contentContainer = new OverlayLayoutNode();

        layoutNode = new FlexLayoutNode
        {
            Orientation = LayoutOrientation.Vertical,
            CrossAlign  = LayoutAlignment.Stretch
        };

        layoutNode.AddNode(tabBarNode);
        layoutNode.AddNode(contentContainer, LayoutItemOptions.FillHeight);
        layoutNode.AttachNode(this);

        Height = TAB_HEIGHT;
    }

    /// <summary>
    ///     获取或设置当前显示页签改变后执行的回调。
    /// </summary>
    public Action? OnTabChanged { get; set; }

    /// <summary>
    ///     添加页签，并接管对应内容节点的挂载与释放。
    /// </summary>
    public void AddTab
    (
        ReadOnlySeString  label,
        NodeBase          contentNode,
        ReadOnlySeString? tooltip    = null,
        Action?           tabChanged = null
    ) =>
        AddTab
        (
            new TabBarEntry
            {
                Label   = label,
                Tooltip = tooltip,
                OnClick = tabChanged
            },
            contentNode
        );

    /// <summary>
    ///     使用页签定义添加内容，支持通过游戏文本表编号设置页签名称。
    /// </summary>
    public void AddTab(TabBarEntry entry, NodeBase contentNode)
    {
        var index = contentNodes.Count;
        contentNodes.Add(contentNode);
        contentNode.IsVisible = index is 0;
        contentContainer.AddNode(contentNode);

        tabBarNode.AddTab
        (
            new TabBarEntry
            {
                Label     = entry.Label,
                TextId    = entry.TextId,
                SheetType = entry.SheetType,
                Tooltip   = entry.Tooltip,
                OnClick = () =>
                {
                    for (var contentIndex = 0; contentIndex < contentNodes.Count; contentIndex++)
                        contentNodes[contentIndex].IsVisible = contentIndex == index;

                    RecalculateLayout();
                    entry.OnClick?.Invoke();
                    OnTabChanged?.Invoke();
                }
            }
        );
    }

    /// <inheritdoc />
    public void RecalculateLayout()
    {
        layoutNode.Size = Size;
        layoutNode.RecalculateLayout();
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();
        RecalculateLayout();
    }

    #region 常量

    private const float TAB_HEIGHT = 24;

    #endregion
}
