using System.Numerics;
using AddonToolkit.BaseTypes;
using AddonToolkit.BaseTypes.ComponentNode;
using AddonToolkit.Classes;
using AddonToolkit.Enums;
using AddonToolkit.Interfaces;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Text.ReadOnly;

namespace AddonToolkit.Nodes;

/// <summary>
///     管理页签栏及其内容区域，支持自适应尺寸、内容对齐、页签增删启禁与手柄导航的复合页签容器。
/// </summary>
public class TabbedContentNode : ResNode, ILayoutUpdatable, IControllerNavigable
{
    private readonly LayerLayoutNode contentContainer;
    private readonly FlexLayoutNode  layoutNode;
    private readonly List<NodeBase>  contentNodes = [];
    private readonly List<Action?>   tabCallbacks = [];

    private int  selectedIndex = -1;
    private bool isUpdatingLayout;

    /// <summary>
    ///     创建页签内容容器。
    /// </summary>
    public TabbedContentNode()
    {
        TabBar = new TabBarNode
        {
            Height = DEFAULT_TAB_HEIGHT
        };

        contentContainer = new LayerLayoutNode();

        layoutNode = new FlexLayoutNode
        {
            Orientation = LayoutOrientation.Vertical,
            CrossAlign  = LayoutAlignment.Stretch
        };

        layoutNode.AddNode(TabBar);
        layoutNode.AddNode(contentContainer, LayoutItemOptions.FillHeight);
        layoutNode.OnSizeUpdated = HandleRootSizeUpdated;
        layoutNode.AttachNode(this);

        Height = DEFAULT_TAB_HEIGHT;
    }

    /// <summary>
    ///     获取内部的页签栏节点。
    /// </summary>
    public TabBarNode TabBar { get; }

    /// <summary>
    ///     获取所有页签按钮的只读集合。
    /// </summary>
    public IReadOnlyList<TabBarRadioButtonNode> TabButtons => TabBar.TabButtons;

    /// <summary>
    ///     获取所有页签内容节点的只读集合。
    /// </summary>
    public IReadOnlyList<NodeBase> ContentNodes => contentNodes;

    /// <summary>
    ///     获取当前页签数量。
    /// </summary>
    public int TabCount => contentNodes.Count;

    /// <summary>
    ///     获取或设置当前选中页签的索引；未选中任何页签时为 -1。
    /// </summary>
    public int SelectedIndex
    {
        get => selectedIndex;
        set => SelectTab(value);
    }

    /// <summary>
    ///     获取当前激活页签对应的内容节点。
    /// </summary>
    public NodeBase? ActiveContentNode =>
        selectedIndex >= 0 &&
        selectedIndex < contentNodes.Count ?
            contentNodes[selectedIndex] :
            null;

    /// <summary>
    ///     获取当前激活页签对应的页签按钮节点。
    /// </summary>
    public TabBarRadioButtonNode? ActiveTabButton =>
        selectedIndex >= 0 &&
        selectedIndex < TabBar.TabButtons.Count ?
            TabBar.TabButtons[selectedIndex] :
            null;

    /// <summary>
    ///     获取或设置页签栏高度。
    /// </summary>
    public float TabBarHeight
    {
        get => TabBar.Height;
        set
        {
            if (TabBar.Height.Equals(value))
                return;

            TabBar.Height = value;
            RecalculateLayout();
        }
    }

    /// <summary>
    ///     获取或设置页签栏与内容区域之间的间距。
    /// </summary>
    public float TabBarSpacing
    {
        get => layoutNode.ItemSpacing;
        set
        {
            if (layoutNode.ItemSpacing.Equals(value))
                return;

            layoutNode.ItemSpacing = value;
            RecalculateLayout();
        }
    }

    /// <summary>
    ///     获取或设置是否将页签栏置于内容区域底部。
    /// </summary>
    public bool TabBarAtBottom
    {
        get => layoutNode.Reverse;
        set
        {
            if (layoutNode.Reverse == value)
                return;

            layoutNode.Reverse = value;
            RecalculateLayout();
        }
    }

    /// <summary>
    ///     获取或设置整体容器内边距。
    /// </summary>
    public LayoutEdges Padding
    {
        get => layoutNode.Padding;
        set
        {
            if (layoutNode.Padding == value)
                return;

            layoutNode.Padding = value;
            RecalculateLayout();
        }
    }

    /// <summary>
    ///     获取或设置内容区域内边距。
    /// </summary>
    public LayoutEdges ContentPadding
    {
        get => contentContainer.Padding;
        set
        {
            if (contentContainer.Padding == value)
                return;

            contentContainer.Padding = value;
            RecalculateLayout();
        }
    }

    /// <summary>
    ///     获取或设置内容节点的默认水平对齐方式。
    /// </summary>
    public LayoutAlignment ContentHorizontalAlign
    {
        get => contentContainer.DefaultHorizontalAlign;
        set
        {
            if (contentContainer.DefaultHorizontalAlign == value)
                return;

            contentContainer.DefaultHorizontalAlign = value;
            RecalculateLayout();
        }
    }

    /// <summary>
    ///     获取或设置内容节点的默认垂直对齐方式。
    /// </summary>
    public LayoutAlignment ContentVerticalAlign
    {
        get => contentContainer.DefaultVerticalAlign;
        set
        {
            if (contentContainer.DefaultVerticalAlign == value)
                return;

            contentContainer.DefaultVerticalAlign = value;
            RecalculateLayout();
        }
    }

    /// <summary>
    ///     获取或设置是否裁剪超出内容区域边界的子节点。
    /// </summary>
    public bool ClipContents
    {
        get => contentContainer.ClipContents;
        set => contentContainer.ClipContents = value;
    }

    /// <summary>
    ///     获取或设置容器是否根据页签栏与当前激活内容自动调整尺寸。
    /// </summary>
    public LayoutAutoSize AutoSize
    {
        get;
        set
        {
            if (field == value)
                return;

            field                     = value;
            layoutNode.AutoSize       = value;
            contentContainer.AutoSize = value;
            layoutNode.SetItemOptions
            (
                contentContainer,
                value.HasFlag(LayoutAutoSize.Height) ?
                    LayoutItemOptions.Default :
                    LayoutItemOptions.FillHeight
            );
            RecalculateLayout();
        }
    }

    /// <inheritdoc />
    public int NavIndex
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            RecalculateNavigation();
        }
    }

    /// <inheritdoc />
    public int NavLeft
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            RecalculateNavigation();
        }
    }

    /// <inheritdoc />
    public int NavRight
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            RecalculateNavigation();
        }
    }

    /// <inheritdoc />
    public int NavUp
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            RecalculateNavigation();
        }
    }

    /// <inheritdoc />
    public int NavDown
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            RecalculateNavigation();
        }
    }

    /// <summary>
    ///     获取或设置当前显示页签改变后执行的回调。
    /// </summary>
    public Action? OnTabChanged { get; set; }

    /// <summary>
    ///     获取或设置当前选中页签索引变化后执行的回调。
    /// </summary>
    public Action<int>? OnSelectionChanged { get; set; }

    /// <summary>
    ///     添加页签，并接管对应内容节点的挂载与释放。
    /// </summary>
    public void AddTab
    (
        ReadOnlySeString  label,
        NodeBase          contentNode,
        ReadOnlySeString? tooltip        = null,
        Action?           tabChanged     = null,
        bool              isEnabled      = true,
        LayoutItemOptions contentOptions = default
    ) =>
        AddTab
        (
            new TabBarEntry
            {
                Label     = label,
                Tooltip   = tooltip,
                OnClick   = tabChanged,
                IsEnabled = isEnabled
            },
            contentNode,
            contentOptions
        );

    /// <summary>
    ///     使用页签定义添加内容，支持通过游戏文本表编号设置页签名称与独立内容布局参数。
    /// </summary>
    public void AddTab
    (
        TabBarEntry       entry,
        NodeBase          contentNode,
        LayoutItemOptions contentOptions = default
    )
    {
        var index = contentNodes.Count;
        contentNodes.Add(contentNode);
        tabCallbacks.Add(entry.OnClick);

        var shouldSelect = selectedIndex < 0 &&
                           entry.IsEnabled;

        if (shouldSelect)
            selectedIndex = index;

        contentNode.IsVisible = shouldSelect;
        contentContainer.AddNode(contentNode, contentOptions);

        TabBar.AddTab
        (
            new TabBarEntry
            {
                Label     = entry.Label,
                TextId    = entry.TextId,
                SheetType = entry.SheetType,
                Tooltip   = entry.Tooltip,
                IsEnabled = entry.IsEnabled,
                OnClick = () =>
                {
                    var currentIndex = contentNodes.IndexOf(contentNode);

                    if (currentIndex >= 0)
                        SelectTabInternal(currentIndex, false, true);
                }
            }
        );

        if (shouldSelect)
            TabBar.SelectTab(index);

        RecalculateLayout();
    }

    /// <summary>
    ///     按索引切换到指定页签。
    /// </summary>
    public void SelectTab(int index) =>
        SelectTabInternal(index, true, true);

    /// <summary>
    ///     按标签文本切换到指定页签。
    /// </summary>
    public void SelectTab(ReadOnlySeString label)
    {
        var index = FindTabIndex(label);

        if (index >= 0)
            SelectTabInternal(index, true, true);
    }

    /// <summary>
    ///     按索引设置指定页签的启用状态。
    /// </summary>
    public void SetTabEnabled(int index, bool isEnabled)
    {
        if ((uint)index >= (uint)contentNodes.Count)
            return;

        TabBar.SetTabEnabled(index, isEnabled);

        if (NavIndex is not 0)
            RecalculateNavigation();
    }

    /// <summary>
    ///     按索引启用指定页签。
    /// </summary>
    public void EnableTab(int index) =>
        SetTabEnabled(index, true);

    /// <summary>
    ///     按标签文本启用指定页签。
    /// </summary>
    public void EnableTab(ReadOnlySeString label)
    {
        var index = FindTabIndex(label);

        if (index >= 0)
            SetTabEnabled(index, true);
    }

    /// <summary>
    ///     按索引禁用指定页签。
    /// </summary>
    public void DisableTab(int index) =>
        SetTabEnabled(index, false);

    /// <summary>
    ///     按标签文本禁用指定页签。
    /// </summary>
    public void DisableTab(ReadOnlySeString label)
    {
        var index = FindTabIndex(label);

        if (index >= 0)
            SetTabEnabled(index, false);
    }

    /// <summary>
    ///     按索引移除并释放指定页签及其内容节点。
    /// </summary>
    public void RemoveTab(int index)
    {
        if ((uint)index >= (uint)contentNodes.Count)
            return;

        var removedNode = contentNodes[index];
        contentNodes.RemoveAt(index);
        tabCallbacks.RemoveAt(index);
        TabBar.RemoveTab(index);
        contentContainer.RemoveNode(removedNode);

        if (contentNodes.Count is 0)
        {
            selectedIndex = -1;
            RecalculateLayout();
            return;
        }

        if (selectedIndex == index)
        {
            selectedIndex = -1;
            var nextIndex = FindNearestEnabledTabIndex(Math.Min(index, contentNodes.Count - 1));

            if (nextIndex >= 0)
                SelectTabInternal(nextIndex, true, true);
            else
                RecalculateLayout();

            return;
        }

        if (selectedIndex > index)
            selectedIndex--;

        RecalculateLayout();
    }

    /// <summary>
    ///     按标签文本移除并释放指定页签及其内容节点。
    /// </summary>
    public void RemoveTab(ReadOnlySeString label)
    {
        var index = FindTabIndex(label);

        if (index >= 0)
            RemoveTab(index);
    }

    /// <summary>
    ///     清空并释放所有页签与内容节点。
    /// </summary>
    public void Clear()
    {
        selectedIndex = -1;
        contentNodes.Clear();
        tabCallbacks.Clear();
        TabBar.Clear();
        contentContainer.Clear();
        RecalculateLayout();
    }

    /// <inheritdoc />
    public void RecalculateLayout()
    {
        if (IsDisposed ||
            isUpdatingLayout)
            return;

        isUpdatingLayout = true;

        try
        {
            ApplyLayoutSizing();
            contentContainer.RecalculateLayout();
            layoutNode.RecalculateLayout();
            SyncSizeFromRoot();

            if (NavIndex is not 0)
                RecalculateNavigation();
        }
        finally
        {
            isUpdatingLayout = false;
        }
    }

    /// <summary>
    ///     根据当前激活页签与可用控件重新计算页签栏和内容区的手柄导航索引。
    /// </summary>
    public void RecalculateNavigation()
    {
        if (IsDisposed ||
            NavIndex is 0)
            return;

        var enabledTabs = new List<TabBarRadioButtonNode>(TabBar.TabButtons.Count);

        foreach (var tabButton in TabBar.TabButtons)
        {
            if (tabButton is { IsDisposed: false, IsVisible: true, IsEnabled: true })
                enabledTabs.Add(tabButton);
            else
                ClearNavigation(tabButton);
        }

        for (var i = 0; i < contentNodes.Count; i++)
        {
            if (i != selectedIndex)
                ClearNavigationRecursive(contentNodes[i]);
        }

        var activeControls = new List<ComponentNode>();

        if (ActiveContentNode is { } activeContent)
            CollectNavigableNodes(activeContent, activeControls);

        var nextNavIndex = NavIndex;

        foreach (var tabButton in enabledTabs)
        {
            tabButton.NavIndex = nextNavIndex;
            nextNavIndex++;
        }

        foreach (var control in activeControls)
        {
            control.NavIndex = nextNavIndex;
            nextNavIndex++;
        }

        var activeTabNavIndex = 0;

        if (ActiveTabButton is { } activeTab &&
            enabledTabs.Contains(activeTab))
            activeTabNavIndex = activeTab.NavIndex;
        else if (enabledTabs.Count > 0)
            activeTabNavIndex = enabledTabs[0].NavIndex;

        var firstContentNavIndex = activeControls.Count > 0 ?
                                       activeControls[0].NavIndex :
                                       0;
        var lastContentNavIndex = activeControls.Count > 0 ?
                                      activeControls[^1].NavIndex :
                                      0;

        for (var i = 0; i < enabledTabs.Count; i++)
        {
            var tabButton = enabledTabs[i];

            if (enabledTabs.Count > 1)
            {
                tabButton.NavLeft = i is 0 ?
                                        enabledTabs[^1].NavIndex :
                                        enabledTabs[i - 1].NavIndex;
                tabButton.NavRight = i == enabledTabs.Count - 1 ?
                                         enabledTabs[0].NavIndex :
                                         enabledTabs[i + 1].NavIndex;
            }
            else
            {
                tabButton.NavLeft  = NavLeft;
                tabButton.NavRight = NavRight;
            }

            if (TabBarAtBottom)
            {
                tabButton.NavUp = lastContentNavIndex is not 0 ?
                                      lastContentNavIndex :
                                      NavUp;
                tabButton.NavDown = NavDown is not 0 ?
                                        NavDown :
                                        firstContentNavIndex;
            }
            else
            {
                tabButton.NavUp = NavUp is not 0 ?
                                      NavUp :
                                      lastContentNavIndex;
                tabButton.NavDown = firstContentNavIndex is not 0 ?
                                        firstContentNavIndex :
                                        NavDown;
            }
        }

        for (var i = 0; i < activeControls.Count; i++)
        {
            var control = activeControls[i];
            control.NavLeft  = NavLeft;
            control.NavRight = NavRight;
            control.NavUp = i is 0 ?
                                ResolveFirstContentNavUp(activeTabNavIndex, lastContentNavIndex) :
                                activeControls[i - 1].NavIndex;
            control.NavDown = i == activeControls.Count - 1 ?
                                  ResolveLastContentNavDown(activeTabNavIndex, firstContentNavIndex) :
                                  activeControls[i + 1].NavIndex;
        }
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();

        if (isUpdatingLayout)
            return;

        RecalculateLayout();
    }

    private void SelectTabInternal
    (
        int  index,
        bool syncTabBar,
        bool invokeCallbacks
    )
    {
        if ((uint)index >= (uint)contentNodes.Count)
            return;

        if (!TabBar.TabButtons[index].IsEnabled)
            return;

        if (selectedIndex == index)
            return;

        selectedIndex = index;

        if (syncTabBar)
            TabBar.SelectTab(index);

        for (var contentIndex = 0; contentIndex < contentNodes.Count; contentIndex++)
            contentNodes[contentIndex].IsVisible = contentIndex == index;

        RecalculateLayout();

        if (!invokeCallbacks)
            return;

        tabCallbacks[index]?.Invoke();
        OnSelectionChanged?.Invoke(index);
        OnTabChanged?.Invoke();
    }

    private void ApplyLayoutSizing()
    {
        switch (AutoSize)
        {
            case LayoutAutoSize.None:
                if (layoutNode.Size != Size)
                    layoutNode.Size = Size;

                break;

            case LayoutAutoSize.Height:
                if (!layoutNode.Width.Equals(Width))
                    layoutNode.Width = Width;

                break;

            case LayoutAutoSize.Width:
                if (!layoutNode.Height.Equals(Height))
                    layoutNode.Height = Height;

                break;
        }
    }

    private void HandleRootSizeUpdated()
    {
        if (IsDisposed       ||
            isUpdatingLayout ||
            AutoSize is LayoutAutoSize.None)
            return;

        isUpdatingLayout = true;

        try
        {
            SyncSizeFromRoot();
        }
        finally
        {
            isUpdatingLayout = false;
        }
    }

    private void SyncSizeFromRoot()
    {
        if (IsDisposed ||
            AutoSize is LayoutAutoSize.None)
            return;

        var targetWidth = AutoSize.HasFlag(LayoutAutoSize.Width) ?
                              layoutNode.Width :
                              Width;
        var minHeight = TabBar.Height + layoutNode.Padding.VerticalTotal;
        var targetHeight = AutoSize.HasFlag(LayoutAutoSize.Height) ?
                               MathF.Max(minHeight, layoutNode.Height) :
                               Height;

        var targetSize = new Vector2(targetWidth, targetHeight);

        if (Size != targetSize)
            Size = targetSize;
    }

    private int FindTabIndex(ReadOnlySeString label)
    {
        for (var i = 0; i < TabBar.TabButtons.Count; i++)
        {
            if (TabBar.TabButtons[i].String == label)
                return i;
        }

        return -1;
    }

    private int FindNearestEnabledTabIndex(int startIndex)
    {
        for (var i = startIndex; i < TabBar.TabButtons.Count; i++)
        {
            if (TabBar.TabButtons[i].IsEnabled)
                return i;
        }

        for (var i = startIndex - 1; i >= 0; i--)
        {
            if (TabBar.TabButtons[i].IsEnabled)
                return i;
        }

        return -1;
    }

    private int ResolveFirstContentNavUp(int activeTabNavIndex, int lastContentNavIndex)
    {
        if (TabBarAtBottom)
        {
            if (NavUp is not 0)
                return NavUp;

            return activeTabNavIndex is not 0 ?
                       activeTabNavIndex :
                       lastContentNavIndex;
        }

        if (activeTabNavIndex is not 0)
            return activeTabNavIndex;

        return NavUp is not 0 ?
                   NavUp :
                   lastContentNavIndex;
    }

    private int ResolveLastContentNavDown(int activeTabNavIndex, int firstContentNavIndex)
    {
        if (TabBarAtBottom)
        {
            if (activeTabNavIndex is not 0)
                return activeTabNavIndex;

            return NavDown is not 0 ?
                       NavDown :
                       firstContentNavIndex;
        }

        if (NavDown is not 0)
            return NavDown;

        return activeTabNavIndex is not 0 ?
                   activeTabNavIndex :
                   firstContentNavIndex;
    }

    private static void ClearNavigation(ComponentNode component)
    {
        if (component.IsDisposed)
            return;

        component.NavIndex = 0;
        component.NavLeft  = 0;
        component.NavRight = 0;
        component.NavUp    = 0;
        component.NavDown  = 0;
    }

    private static void ClearNavigationRecursive(NodeBase node)
    {
        if (node.IsDisposed)
            return;

        switch (node)
        {
            case ComponentNode component:
                ClearNavigation(component);
                break;

            case LayoutNode layout:
                foreach (var child in layout.Nodes)
                    ClearNavigationRecursive(child);

                break;

            case CollapsingHeaderNode collapsingHeader:
                foreach (var child in collapsingHeader.Nodes)
                    ClearNavigationRecursive(child);

                break;

            case RadioButtonGroupNode radioGroup:
                foreach (var radioButton in radioGroup.RadioButtons)
                    ClearNavigation(radioButton);

                break;

            case TabBarNode nestedTabBar:
                foreach (var tabButton in nestedTabBar.TabButtons)
                    ClearNavigation(tabButton);

                break;

            case TabbedContentNode nestedTabs:
                foreach (var tabButton in nestedTabs.TabButtons)
                    ClearNavigation(tabButton);

                foreach (var child in nestedTabs.ContentNodes)
                    ClearNavigationRecursive(child);

                break;
        }
    }

    private static void CollectNavigableNodes(NodeBase node, List<ComponentNode> result)
    {
        if (node.IsDisposed)
            return;

        if (!node.IsVisible)
        {
            ClearNavigationRecursive(node);
            return;
        }

        switch (node)
        {
            case ComponentNode component:
                if (component.NodeFlags.HasFlag(NodeFlags.Enabled))
                    result.Add(component);
                else
                    ClearNavigation(component);

                break;

            case LayoutNode layout:
                foreach (var child in layout.Nodes)
                    CollectNavigableNodes(child, result);

                break;

            case CollapsingHeaderNode collapsingHeader:
                if (collapsingHeader.IsCollapsed)
                {
                    foreach (var child in collapsingHeader.Nodes)
                        ClearNavigationRecursive(child);
                }
                else
                {
                    foreach (var child in collapsingHeader.Nodes)
                        CollectNavigableNodes(child, result);
                }

                break;

            case RadioButtonGroupNode radioGroup:
                foreach (var radioButton in radioGroup.RadioButtons)
                    CollectNavigableNodes(radioButton, result);

                break;

            case TabBarNode nestedTabBar:
                foreach (var tabButton in nestedTabBar.TabButtons)
                    CollectNavigableNodes(tabButton, result);

                break;

            case TabbedContentNode nestedTabs:
                foreach (var tabButton in nestedTabs.TabButtons)
                    CollectNavigableNodes(tabButton, result);

                for (var i = 0; i < nestedTabs.ContentNodes.Count; i++)
                {
                    if (i == nestedTabs.SelectedIndex)
                        CollectNavigableNodes(nestedTabs.ContentNodes[i], result);
                    else
                        ClearNavigationRecursive(nestedTabs.ContentNodes[i]);
                }

                break;
        }
    }

    #region 常量

    private const float DEFAULT_TAB_HEIGHT = 24;

    #endregion
}
