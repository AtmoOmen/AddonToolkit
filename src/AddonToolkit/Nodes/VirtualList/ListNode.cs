using System.Numerics;
using AddonToolkit.Interfaces;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Data.Parsing.Uld;

namespace AddonToolkit.Nodes;

/// <summary>
///     基于固定项高与节点池复用的虚拟化滚动列表控件。
/// </summary>
public unsafe class ListNode<T, TU> : ResNode, IControllerNavigable, ILayoutUpdatable where TU : ListItemNode<T>, IListItemNode, new()
{
    private readonly float    itemHeight;
    private readonly List<TU> nodeList = [];

    private int nodeCount;
    private int scrollPosition;

    /// <summary>
    ///     创建虚拟化滚动列表。
    /// </summary>
    public ListNode()
    {
        itemHeight = TU.ItemHeight;

        ScrollBarNode = new ScrollBarNode
        {
            OnValueChanged   = OnScrollUpdate,
            ScrollSpeed      = (int)itemHeight,
            HideWhenDisabled = true
        };
        ScrollBarNode.AttachNode(this);

        NoResultsTextNodeContainer = new ResNode
        {
            IsVisible = false
        };
        NoResultsTextNodeContainer.AttachNode(this);

        NoResultsTextNode = new TextNode
        {
            AlignmentType = AlignmentType.Center,
            TextId        = NO_RESULTS_TEXT_ID,
            SheetType     = NodeData.SheetType.Addon
        };
        NoResultsTextNode.AttachNode(NoResultsTextNodeContainer);

        AddEvent(AtkEventType.MouseWheel, OnMouseWheel);
        AddNodeFlags(NodeFlags.HasCollision);
    }

    /// <summary>
    ///     向上翻页的手柄导航哨兵节点。
    /// </summary>
    public ListNavNode? UpwardsNavNode { get; private set; }

    /// <summary>
    ///     向下翻页的手柄导航哨兵节点。
    /// </summary>
    public ListNavNode? DownwardsNavNode { get; private set; }

    /// <summary>
    ///     内部滚动条节点。
    /// </summary>
    public ScrollBarNode ScrollBarNode { get; }

    /// <summary>
    ///     无结果提示文本容器。
    /// </summary>
    public ResNode NoResultsTextNodeContainer { get; }

    /// <summary>
    ///     无结果提示文本节点。
    /// </summary>
    public TextNode NoResultsTextNode { get; }

    /// <summary>
    ///     列表为空时是否显示占位提示文本。
    /// </summary>
    public bool ShowNoResultsPlaceholder { get; set; } = true;

    /// <summary>
    ///     选中列表项时触发的回调。
    /// </summary>
    public Action<T?>? OnItemSelected { get; set; }

    /// <summary>
    ///     列表项交互状态发生变化时执行的回调。
    /// </summary>
    public Action<TU, T>? OnItemStateChanged { get; set; }

    /// <summary>
    ///     所有列表项使用的共享上下文，赋值后立即刷新已有列表项。
    /// </summary>
    public object? NodeReferenceData
    {
        get;
        set
        {
            field = value;

            foreach (var node in nodeList)
            {
                node.ReferenceData = value;
                node.Refresh();
            }
        }
    }

    /// <summary>
    ///     是否允许选择列表项，赋值后立即更新已有列表项交互状态。
    /// </summary>
    public bool EnableSelection
    {
        get;
        set
        {
            field = value;

            foreach (var node in nodeList)
                node.EnableSelection = value && !node.InteractionsDisabled;
        }
    } = true;

    /// <summary>
    ///     当前已选中的数据项集合。
    /// </summary>
    public List<T> SelectedItems { get; private set; } = [];

    /// <summary>
    ///     列表项之间的垂直间距。
    /// </summary>
    public float ItemSpacing
    {
        get;
        set
        {
            if (field.Equals(value))
                return;

            field = value;

            if (Height > 0)
                FullRebuild();
        }
    }

    /// <summary>
    ///     更新 <see cref="OptionsList" /> 时是否自动重置滚动位置到顶部。
    /// </summary>
    public bool AutoResetScroll { get; set; } = true;

    /// <summary>
    ///     用于渲染的数据源列表。
    /// </summary>
    public required List<T> OptionsList
    {
        get;
        set
        {
            field = value;

            var newNodeCount = (int)(Height / (itemHeight + ItemSpacing));

            if (newNodeCount != nodeCount)
                FullRebuild();
            else
            {
                PopulateNodes();
                RecalculateScroll();
            }

            NoResultsTextNodeContainer.IsVisible = value.Count is 0 && ShowNoResultsPlaceholder;

            if (AutoResetScroll)
                ResetScroll();
        }
    } = [];

    /// <summary>
    ///     当前池化列表项节点的只读集合。
    /// </summary>
    public IReadOnlyList<TU> OptionNodes => nodeList;

    /// <summary>
    ///     是否允许多选。
    /// </summary>
    public bool AllowMultipleSelection { get; set; }

    /// <inheritdoc />
    public int NavIndex { get; set; }

    /// <inheritdoc />
    public int NavLeft { get; set; }

    /// <inheritdoc />
    public int NavRight { get; set; }

    /// <inheritdoc />
    public int NavUp { get; set; }

    /// <inheritdoc />
    public int NavDown { get; set; }

    /// <summary>
    ///     重置滚动位置至顶部。
    /// </summary>
    public void ResetScroll()
    {
        scrollPosition               = 0;
        ScrollBarNode.ScrollPosition = 0;
        PopulateNodes();
    }

    /// <summary>
    ///     清空当前选中项。
    /// </summary>
    public void ClearSelection()
    {
        SelectedItems.Clear();
        PopulateNodes();
    }

    /// <summary>
    ///     刷新当前可见列表项的展示数据。
    /// </summary>
    public void Update()
    {
        NoResultsTextNodeContainer.IsVisible = !NoResultsTextNode.String.IsEmpty &&
                                               OptionsList.Count is 0            &&
                                               ShowNoResultsPlaceholder;

        PopulateNodes();

        foreach (var node in nodeList)
        {
            if (node.IsVisible)
                node.Update();
        }
    }

    /// <summary>
    ///     重建池化列表项节点与导航节点。
    /// </summary>
    public void FullRebuild()
    {
        UpwardsNavNode?.Dispose();
        UpwardsNavNode = null;

        DownwardsNavNode?.Dispose();
        DownwardsNavNode = null;

        foreach (var node in nodeList)
            node.Dispose();
        nodeList.Clear();

        scrollPosition = Math.Clamp(scrollPosition, 0, Math.Max(OptionsList.Count - nodeCount, 0));
        SelectedItems.Clear();

        UpwardsNavNode = new ListNavNode
        {
            Position        = Vector2.Zero,
            Size            = new Vector2(Width, NAV_SENTINEL_HEIGHT),
            OnUpNavReceived = OnUpNavReceived,
            IsVisible       = NavIndex is not 0
        };
        UpwardsNavNode.AttachNode(this);

        RebuildNodeList();

        DownwardsNavNode = new ListNavNode
        {
            Position          = new Vector2(0,     Height - NAV_SENTINEL_HEIGHT),
            Size              = new Vector2(Width, NAV_SENTINEL_HEIGHT),
            OnDownNavReceived = OnDownNavReceived,
            IsVisible         = NavIndex is not 0
        };
        DownwardsNavNode.AttachNode(this);

        PopulateNodes();
        RecalculateScroll();
    }

    /// <inheritdoc />
    public void RecalculateLayout()
    {
        ScrollBarNode.Size     = new Vector2(SCROLL_BAR_WIDTH,         Height);
        ScrollBarNode.Position = new Vector2(Width - SCROLL_BAR_WIDTH, 0);

        NoResultsTextNodeContainer.Size     = new Vector2(Width - SCROLL_BAR_WIDTH, Height);
        NoResultsTextNodeContainer.Position = Vector2.Zero;

        NoResultsTextNode.Size     = NoResultsTextNodeContainer.Size;
        NoResultsTextNode.Position = Vector2.Zero;

        var newNodeCount = (int)(Height / (itemHeight + ItemSpacing));

        if (newNodeCount != nodeCount)
            FullRebuild();

        var itemWidth = MathF.Max(0, ScrollBarNode.Bounds.Left - SCROLL_BAR_WIDTH);

        foreach (var node in nodeList)
            node.Width = itemWidth;

        UpwardsNavNode?.Width   = Width;
        DownwardsNavNode?.Width = Width;

        RecalculateScroll();
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();
        RecalculateLayout();
    }

    private void RebuildNodeList()
    {
        nodeCount = (int)(Height / (itemHeight + ItemSpacing));

        if (nodeCount < 1)
            return;

        var itemWidth = MathF.Max(0, ScrollBarNode.Bounds.Left - SCROLL_BAR_WIDTH);

        for (var index = 0; index < nodeCount; index++)
        {
            var node = new TU
            {
                ReferenceData   = NodeReferenceData,
                EnableSelection = EnableSelection,
                Size            = new Vector2(itemWidth, itemHeight),
                Position        = new Vector2(0,         index * (itemHeight + ItemSpacing)),
                OnClick = clickedNode =>
                {
                    SelectItem(((TU)clickedNode).ItemData);
                    OnItemSelected?.Invoke(((TU)clickedNode).ItemData);
                },
                IsVisible = false
            };

            node.OnStateChanged = () =>
            {
                if (node.ItemData is { } itemData)
                    OnItemStateChanged?.Invoke(node, itemData);
            };

            node.AttachNode(this);
            nodeList.Add(node);
        }
    }

    private void PopulateNodes()
    {
        var visibilityChanged = false;

        for (var nodeIndex = 0; nodeIndex < nodeList.Count; nodeIndex++)
        {
            var node      = nodeList[nodeIndex];
            var dataIndex = scrollPosition + nodeIndex;
            visibilityChanged |= node.IsVisible != (dataIndex < OptionsList.Count);

            if (dataIndex < OptionsList.Count)
            {
                var item = OptionsList[dataIndex];
                node.ItemData            = item;
                node.IsVisible           = true;
                node.ShowClickableCursor = EnableSelection && !node.InteractionsDisabled;
                node.IsSelected          = SelectedItems.Any(selectedItem => node.ItemData.AreEqual(selectedItem));
            }
            else
            {
                node.IsVisible           = false;
                node.ShowClickableCursor = false;
            }
        }

        if (visibilityChanged &&
            ParentAddon is not null)
            ParentAddon->UpdateCollisionNodeList(false);
    }

    private void SelectItem(T? item)
    {
        if (item is null)
            return;

        if (!AllowMultipleSelection)
            SelectedItems.Clear();

        if (!SelectedItems.Remove(item))
            SelectedItems.Add(item);

        foreach (var node in nodeList)
        {
            if (node.ItemData is null &&
                !AllowMultipleSelection)
                node.IsSelected = false;
            else
                node.IsSelected = SelectedItems.Any(selectedItem => node.ItemData.AreEqual(selectedItem));
        }
    }

    private void RecalculateScroll()
    {
        if (OptionsList.Count < nodeCount)
        {
            ScrollBarNode.ScrollPosition = 0;
            ScrollBarNode.IsEnabled      = false;
        }

        if (NavIndex is not 0)
        {
            UpwardsNavNode?.NavIndex = NavIndex;
            UpwardsNavNode?.NavUp    = NavUp;
            UpwardsNavNode?.NavLeft  = NavLeft;
            UpwardsNavNode?.NavRight = NavRight;
            UpwardsNavNode?.NavDown  = NavIndex + 1;

            DownwardsNavNode?.NavIndex = (nodeList.Count       * 4) + NavIndex + 1;
            DownwardsNavNode?.NavUp    = ((nodeList.Count - 1) * 4) + NavIndex + 1;
            DownwardsNavNode?.NavLeft  = NavLeft;
            DownwardsNavNode?.NavRight = NavRight;
            DownwardsNavNode?.NavDown  = NavDown;
        }

        for (var index = 0; index < nodeList.Count; index++)
        {
            if (NavIndex is 0)
                continue;

            var node = nodeList[index];

            if (index is 0)
                node.ProcessNav((index * 4) + NavIndex + 1, NavIndex, ((index + 1) * 4) + NavIndex + 1, NavLeft, NavRight);
            else if (index == nodeCount - 1)
                node.ProcessNav((index * 4) + NavIndex + 1, ((index - 1) * 4) + NavIndex + 1, (nodeList.Count * 4) + NavIndex + 1, NavLeft, NavRight);
            else
                node.ProcessNav((index * 4) + NavIndex + 1, ((index - 1) * 4) + NavIndex + 1, ((index + 1) * 4) + NavIndex + 1, NavLeft, NavRight);
        }

        var totalHeight = (int)((OptionsList.Count * (itemHeight + ItemSpacing)) + ItemSpacing);
        ScrollBarNode.UpdateScrollParams((int)(nodeList.Count * (itemHeight + ItemSpacing)), totalHeight);
        ScrollBarNode.ScrollPosition = (int)(scrollPosition * (itemHeight + ItemSpacing));
    }

    private void OnScrollUpdate(int newPosition)
    {
        scrollPosition = (int)(newPosition / (itemHeight + ItemSpacing));
        PopulateNodes();

        if (ParentAddon is not null)
            ParentAddon->UpdateCollisionNodeList(false);
    }

    private void OnMouseWheel
    (
        AtkEventListener* thisPtr,
        AtkEventType      eventType,
        int               eventParam,
        AtkEvent*         atkEvent,
        AtkEventData*     atkEventData
    )
    {
        scrollPosition += atkEventData->IsScrollUp ?
                              -1 :
                              1;
        scrollPosition = Math.Clamp(scrollPosition, 0, Math.Max(0, OptionsList.Count - nodeCount));

        ScrollBarNode.ScrollPosition = (int)(scrollPosition * (itemHeight + ItemSpacing));
        PopulateNodes();

        if (ParentAddon is not null)
            ParentAddon->UpdateCollisionNodeList(false);

        atkEvent->SetEventIsHandled();
    }

    private void OnUpNavReceived()
    {
        if (scrollPosition <= 0)
            return;

        UpwardsNavNode?.NavUp = 0;
        scrollPosition--;
        ScrollBarNode.ScrollPosition = (int)(scrollPosition * (itemHeight + ItemSpacing));
        PopulateNodes();

        if (!AllowMultipleSelection &&
            nodeList.Count > 0)
        {
            var node = nodeList[0];
            node.OnClick?.Invoke(node);
        }

        if (scrollPosition is 0)
            UpwardsNavNode?.NavUp = NavUp;
    }

    private void OnDownNavReceived()
    {
        if (scrollPosition >= OptionsList.Count - nodeList.Count)
            return;

        DownwardsNavNode?.NavDown = 0;
        scrollPosition++;
        ScrollBarNode.ScrollPosition = (int)(scrollPosition * (itemHeight + ItemSpacing));
        PopulateNodes();

        if (!AllowMultipleSelection &&
            nodeList.Count > 0)
        {
            var node = nodeList[^1];
            node.OnClick?.Invoke(node);
        }

        if (scrollPosition is 0)
            DownwardsNavNode?.NavDown = NavDown;
    }

    #region 常量

    private const uint  NO_RESULTS_TEXT_ID  = 5494;
    private const float SCROLL_BAR_WIDTH    = 8;
    private const float NAV_SENTINEL_HEIGHT = 4;

    #endregion
}
