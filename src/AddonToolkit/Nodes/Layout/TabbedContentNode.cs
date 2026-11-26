using AddonToolkit.BaseTypes;
using AddonToolkit.Classes;
using AddonToolkit.Enums;
using AddonToolkit.Interfaces;
using Lumina.Text.ReadOnly;

namespace AddonToolkit.Nodes;

/// <summary>
///     管理页签栏及其内容区域，每次只显示当前选中的内容节点。
/// </summary>
public sealed class TabbedContentNode : LayoutNodeBase, ILayoutFiller
{
    private readonly TabBarNode        tabBarNode;
    private readonly List<NodeBase>    contentNodes = [];
    private readonly FittedContentNode contentContainer;
    private readonly VerticalListNode  layoutNode;

    /// <summary>
    ///     创建页签内容容器。
    /// </summary>
    public TabbedContentNode()
    {
        tabBarNode       = new TabBarNode { Height = TAB_HEIGHT };
        contentContainer = new FittedContentNode();
        layoutNode = new VerticalListNode
        {
            FitWidth     = true,
            InitialNodes = [tabBarNode, contentContainer]
        };
        layoutNode.AttachNode(this);
        Height = TAB_HEIGHT;
    }

    /// <inheritdoc />
    public LayoutFill LayoutFill { get; set; } = LayoutFill.Both;

    /// <summary>
    ///     获取或设置当前显示页签改变后执行的回调。
    /// </summary>
    public Action? OnTabChanged { get; set; }

    /// <summary>
    ///     添加页签，并接管对应内容节点的挂载与释放。
    /// </summary>
    /// <param name="label">页签名称。</param>
    /// <param name="contentNode">此页签对应的内容节点。</param>
    /// <param name="tooltip">悬停时显示的提示。</param>
    /// <param name="tabChanged">选中此页签时执行的回调。</param>
    public void AddTab(ReadOnlySeString label, NodeBase contentNode, ReadOnlySeString? tooltip = null, Action? tabChanged = null)
        => AddTab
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
    /// <param name="entry">页签文本、提示及选中回调。</param>
    /// <param name="contentNode">由容器接管挂载与释放的页签内容。</param>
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
    protected override void RecalculateLayoutCore()
    {
        layoutNode.Size = Size;
        layoutNode.RecalculateLayout();
    }

    #region 常量

    private const float TAB_HEIGHT = 24;

    #endregion
}
