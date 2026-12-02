using System.Numerics;
using AddonToolkit.BaseTypes;
using AddonToolkit.Classes;
using AddonToolkit.Enums;
using AddonToolkit.Interfaces;
using AddonToolkit.Styles;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Nodes;

/// <summary>
///     提供子节点管理、项级布局参数、防重入重算与自动联动能力的布局容器基类。
/// </summary>
public abstract class LayoutNode : ResNode, ILayoutNode, IChildLayoutObserver
{
    private bool            isUpdatingLayout;
    private bool            layoutDirty;
    private bool            pendingLayoutAfterResume;
    private int             suspendDepth;
    private Vector2         lastLayoutSize;
    private NodeBase?       backgroundNode;
    private BackgroundType? backgroundType;

    /// <summary>
    ///     获取受管理的子节点集合。
    /// </summary>
    protected List<NodeBase> NodeList { get; } = [];

    /// <summary>
    ///     获取与 <see cref="NodeList" /> 索引一一对应的子项布局参数集合。
    /// </summary>
    protected List<LayoutItemOptions> OptionList { get; } = [];

    /// <inheritdoc />
    public IReadOnlyList<NodeBase> Nodes => NodeList;

    /// <inheritdoc />
    public LayoutEdges Padding
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            RequestLayout();
        }
    }

    /// <inheritdoc />
    public bool ClipContents
    {
        get => NodeFlags.HasFlag(NodeFlags.Clip);
        set
        {
            if (value)
                AddNodeFlags(NodeFlags.Clip);
            else
                RemoveNodeFlags(NodeFlags.Clip);
        }
    }

    /// <inheritdoc />
    public LayoutAutoSize AutoSize
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            RequestLayout();
        }
    }

    /// <inheritdoc />
    public NodeBase? BackgroundNode
    {
        get => backgroundNode;
        set
        {
            backgroundType = null;
            SetBackgroundNode(value);
        }
    }

    /// <inheritdoc />
    public LayoutEdges BackgroundMargin
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            RequestBackgroundUpdate();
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
            RequestLayout();
        }
    }

    /// <inheritdoc />
    public int NavLeft { get; set; }

    /// <inheritdoc />
    public int NavRight { get; set; }

    /// <inheritdoc />
    public int NavUp { get; set; }

    /// <inheritdoc />
    public int NavDown { get; set; }

    /// <inheritdoc />
    public ICollection<NodeBase> InitialNodes
    {
        set => AddNodes(value);
    }

    /// <inheritdoc />
    public IEnumerable<T> GetNodes<T>() where T : NodeBase =>
        NodeList.OfType<T>();

    /// <inheritdoc />
    public IDisposable SuspendLayout()
    {
        suspendDepth++;
        return new SuspendScope(this);
    }

    /// <inheritdoc />
    public BackgroundType? Background
    {
        get => backgroundType;
        set
        {
            if (backgroundType == value)
                return;

            backgroundType = value;

            if (value is { } type)
                ApplyBackground(ResolvedStyle.GetBackgroundSpec(type));
            else
                SetBackgroundNode(null);
        }
    }

    /// <inheritdoc />
    public NineGridNode SetBackground(BackgroundType type = BackgroundType.GoldFrame)
    {
        backgroundType = type;
        return ApplyBackground(ResolvedStyle.GetBackgroundSpec(type));
    }

    /// <inheritdoc />
    protected override void OnStyleChanged(UIStyle style)
    {
        base.OnStyleChanged(style);

        if (backgroundType is { } type)
            ApplyBackground(style.GetBackgroundSpec(type));
    }

    private NineGridNode ApplyBackground
    (
        NineGridSpec spec
    )
    {
        if (backgroundNode is NineGridNode { IsDisposed: false } existing)
        {
            existing.NineGrid = spec;
            RequestBackgroundUpdate();
            return existing;
        }

        var node = new NineGridNode
        {
            NineGrid = spec
        };
        SetBackgroundNode(node);

        return node;
    }

    private void SetBackgroundNode
    (
        NodeBase? value
    )
    {
        if (ReferenceEquals(backgroundNode, value))
            return;

        if (backgroundNode is { IsDisposed: false } oldBackground)
            oldBackground.Dispose();

        backgroundNode = value;

        if (backgroundNode is null)
            return;

        backgroundNode.AttachNode(this, NodePosition.AsFirstChild);
        RequestBackgroundUpdate();
    }

    /// <inheritdoc />
    public NodeBase? DetachBackground()
    {
        var current = backgroundNode;

        if (current is null)
            return null;

        backgroundNode = null;
        backgroundType = null;

        if (!current.IsDisposed)
            current.DetachNode();

        return current;
    }

    /// <inheritdoc />
    public virtual void AddNode(NodeBase? node, LayoutItemOptions options = default)
    {
        if (node is null)
            return;

        InsertNode(NodeList.Count, node, options);
    }

    /// <inheritdoc />
    public void AddNodes(IEnumerable<NodeBase> nodes)
    {
        using var scope = SuspendLayout();

        foreach (var node in nodes)
            AddNode(node);
    }

    /// <inheritdoc />
    public virtual void InsertNode(int index, NodeBase? node, LayoutItemOptions options = default)
    {
        if (node is null)
            return;

        var clampedIndex = Math.Clamp(index, 0, NodeList.Count);
        NodeList.Insert(clampedIndex, node);
        OptionList.Insert(clampedIndex, options);

        OnChildInserted(clampedIndex, node);
        AttachChildNode(clampedIndex, node);
        RequestLayout();
    }

    /// <inheritdoc />
    public void SetItemOptions(NodeBase node, LayoutItemOptions options)
    {
        var index = NodeList.IndexOf(node);

        if (index < 0)
            return;

        if (OptionList[index] == options)
            return;

        OptionList[index] = options;
        RequestLayout();
    }

    /// <inheritdoc />
    public void UpdateItemOptions(NodeBase node, Func<LayoutItemOptions, LayoutItemOptions> updater)
    {
        var index = NodeList.IndexOf(node);

        if (index < 0)
            return;

        var updated = updater(OptionList[index]);

        if (OptionList[index] == updated)
            return;

        OptionList[index] = updated;
        RequestLayout();
    }

    /// <inheritdoc />
    public LayoutItemOptions GetItemOptions(NodeBase node)
    {
        var index = NodeList.IndexOf(node);

        return index < 0 ?
                   LayoutItemOptions.Default :
                   OptionList[index];
    }

    /// <inheritdoc />
    public virtual bool DetachChild(NodeBase node)
    {
        var index = NodeList.IndexOf(node);

        if (index < 0)
            return false;

        NodeList.RemoveAt(index);
        OptionList.RemoveAt(index);
        OnChildRemoved(index, node);

        if (!node.IsDisposed)
            node.DetachNode();

        RequestLayout();
        return true;
    }

    /// <inheritdoc />
    public virtual void RemoveNode(NodeBase node)
    {
        var index = NodeList.IndexOf(node);

        if (index < 0)
            return;

        NodeList.RemoveAt(index);
        OptionList.RemoveAt(index);
        OnChildRemoved(index, node);

        if (!node.IsDisposed)
            node.Dispose();

        RequestLayout();
    }

    /// <inheritdoc />
    public void RemoveNodes(IEnumerable<NodeBase> nodes)
    {
        using var scope = SuspendLayout();

        foreach (var node in nodes)
            RemoveNode(node);
    }

    /// <inheritdoc />
    public virtual void Clear()
    {
        if (NodeList.Count is 0)
            return;

        using var scope = SuspendLayout();

        for (var i = NodeList.Count - 1; i >= 0; i--)
        {
            var node = NodeList[i];
            NodeList.RemoveAt(i);
            OptionList.RemoveAt(i);
            OnChildRemoved(i, node);

            if (!node.IsDisposed)
                node.Dispose();
        }

        RequestLayout();
    }

    /// <inheritdoc />
    public virtual void ReorderNodes(Comparison<NodeBase> comparison)
    {
        if (NodeList.Count <= 1)
            return;

        var indices = new int[NodeList.Count];

        for (var i = 0; i < indices.Length; i++)
            indices[i] = i;

        Array.Sort(indices, (left, right) => comparison(NodeList[left], NodeList[right]));

        var sortedNodes   = new List<NodeBase>(NodeList.Count);
        var sortedOptions = new List<LayoutItemOptions>(OptionList.Count);

        foreach (var oldIndex in indices)
        {
            sortedNodes.Add(NodeList[oldIndex]);
            sortedOptions.Add(OptionList[oldIndex]);
        }

        NodeList.Clear();
        NodeList.AddRange(sortedNodes);
        OptionList.Clear();
        OptionList.AddRange(sortedOptions);

        OnChildrenReordered(indices);
        RequestLayout();
    }

    /// <inheritdoc />
    public void RecalculateLayout()
    {
        if (IsDisposed)
            return;

        if (suspendDepth > 0)
        {
            pendingLayoutAfterResume = true;
            return;
        }

        if (isUpdatingLayout)
        {
            layoutDirty = true;
            return;
        }

        isUpdatingLayout = true;

        try
        {
            for (var pass = 0; pass < MAX_LAYOUT_PASSES; pass++)
            {
                layoutDirty = false;
                RecalculateLayoutCore();

                if (NavIndex is not 0)
                    RecalculateNavigationCore();

                if (!layoutDirty)
                    break;
            }

            UpdateBackgroundBounds();
        }
        finally
        {
            layoutDirty      = false;
            isUpdatingLayout = false;
        }
    }

    /// <inheritdoc />
    void IChildLayoutObserver.OnChildLayoutInvalidated(NodeBase child)
    {
        if (IsDisposed ||
            isUpdatingLayout)
            return;

        if (NodeList.Contains(child))
            RequestLayout();
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();

        if (Size == lastLayoutSize)
            return;

        lastLayoutSize = Size;
        RecalculateLayout();
    }

    /// <summary>
    ///     请求一次布局重算；处于挂起作用域时仅标记脏状态。
    /// </summary>
    protected void RequestLayout()
    {
        if (suspendDepth > 0)
        {
            pendingLayoutAfterResume = true;
            return;
        }

        RecalculateLayout();
    }

    /// <summary>
    ///     仅更新背景节点的位置与尺寸；处于挂起作用域时延后至恢复布局后执行。
    /// </summary>
    protected void RequestBackgroundUpdate()
    {
        if (suspendDepth > 0)
        {
            pendingLayoutAfterResume = true;
            return;
        }

        UpdateBackgroundBounds();
    }

    /// <summary>
    ///     按容器当前外框与 <see cref="BackgroundMargin" /> 同步背景节点的位置与尺寸。
    /// </summary>
    protected void UpdateBackgroundBounds()
    {
        if (backgroundNode is null)
            return;

        if (backgroundNode.IsDisposed)
        {
            backgroundNode = null;
            return;
        }

        var bgX      = MathF.Round(BackgroundMargin.Left);
        var bgY      = MathF.Round(BackgroundMargin.Top);
        var bgWidth  = MathF.Max(0, Width  - BackgroundMargin.HorizontalTotal);
        var bgHeight = MathF.Max(0, Height - BackgroundMargin.VerticalTotal);

        ApplyChildBounds(backgroundNode, bgX, bgY, bgWidth, bgHeight, true, true);
    }

    /// <summary>
    ///     在当前布局计算末尾安排补充重算（用于嵌套自适应子容器改变另一轴尺寸后的二次收敛）。
    /// </summary>
    protected void RequestSecondPass() =>
        layoutDirty = true;

    /// <summary>
    ///     判断指定索引的子项是否参与当前布局计算。
    /// </summary>
    protected bool IsParticipatedChild(int index)
    {
        var node = NodeList[index];

        if (node.IsDisposed)
            return false;

        var options = OptionList[index];

        if (options.IgnoreLayout)
            return false;

        return node.IsVisible ||
               options.KeepSpaceWhenHidden;
    }

    /// <summary>
    ///     获取节点当前生效的视觉宽度（已计入缩放系数）。
    /// </summary>
    protected static float GetEffectiveWidth(NodeBase node) =>
        node.Width * MathF.Abs(node.ScaleX);

    /// <summary>
    ///     获取节点当前生效的视觉高度（已计入缩放系数）。
    /// </summary>
    protected static float GetEffectiveHeight(NodeBase node) =>
        node.Height * MathF.Abs(node.ScaleY);

    /// <summary>
    ///     将计算得到的视觉位置与尺寸写回子节点，并按需触发子布局重算；返回子布局重算后尺寸是否发生额外变化。
    /// </summary>
    protected static bool ApplyChildBounds
    (
        NodeBase node,
        float    x,
        float    y,
        float    visualWidth,
        float    visualHeight,
        bool     applyWidth,
        bool     applyHeight
    )
    {
        var previousSuppress = node.SuppressParentLayoutNotification;
        node.SuppressParentLayoutNotification = true;

        var extraSizeChanged = false;

        try
        {
            var scaleX = MathF.Abs(node.ScaleX);
            var scaleY = MathF.Abs(node.ScaleY);

            var targetWidth = applyWidth &&
                              scaleX > SCALE_EPSILON ?
                                  MathF.Max(0, visualWidth / scaleX) :
                                  node.Width;
            var targetHeight = applyHeight &&
                               scaleY > SCALE_EPSILON ?
                                   MathF.Max(0, visualHeight / scaleY) :
                                   node.Height;

            var targetWidthUshort  = (ushort)MathF.Round(targetWidth);
            var targetHeightUshort = (ushort)MathF.Round(targetHeight);
            var currentWidth       = (ushort)node.Width;
            var currentHeight      = (ushort)node.Height;

            if (targetWidthUshort  != currentWidth ||
                targetHeightUshort != currentHeight)
            {
                node.Size = new Vector2(targetWidthUshort, targetHeightUshort);

                if (node is ILayoutUpdatable childLayout)
                    childLayout.RecalculateLayout();

                var afterWidth  = (ushort)node.Width;
                var afterHeight = (ushort)node.Height;

                if (afterWidth  != targetWidthUshort ||
                    afterHeight != targetHeightUshort)
                    extraSizeChanged = true;
            }

            var targetPos = new Vector2(x, y);

            if (node.Position != targetPos)
                node.Position = targetPos;
        }
        finally
        {
            node.SuppressParentLayoutNotification = previousSuppress;
        }

        return extraSizeChanged;
    }

    /// <summary>
    ///     按当前 <see cref="AutoSize" /> 策略，根据内容尺寸更新容器自身尺寸。
    /// </summary>
    protected void ApplyAutoSize(float contentWidth, float contentHeight)
    {
        if (AutoSize is LayoutAutoSize.None)
            return;

        var targetWidth = AutoSize.HasFlag(LayoutAutoSize.Width) ?
                              MathF.Max(0, contentWidth + Padding.HorizontalTotal) :
                              Width;
        var targetHeight = AutoSize.HasFlag(LayoutAutoSize.Height) ?
                               MathF.Max(0, contentHeight + Padding.VerticalTotal) :
                               Height;

        var newWidth  = (ushort)MathF.Round(targetWidth);
        var newHeight = (ushort)MathF.Round(targetHeight);
        var newSize   = new Vector2(newWidth, newHeight);

        if ((ushort)Width  == newWidth &&
            (ushort)Height == newHeight)
            return;

        lastLayoutSize = newSize;
        Size           = newSize;
    }

    /// <summary>
    ///     按对齐方式计算子项在可用区间内的起始坐标。
    /// </summary>
    protected static float AlignOffset
    (
        LayoutAlignment alignment,
        float           availableSize,
        float           itemSize,
        float           marginStart,
        float           marginEnd
    ) =>
        alignment switch
        {
            LayoutAlignment.Center => marginStart   + ((availableSize - marginStart - marginEnd - itemSize) * 0.5f),
            LayoutAlignment.End    => availableSize - marginEnd - itemSize,
            _                      => marginStart
        };

    /// <summary>
    ///     为线性排列的组件节点写入循环手柄导航索引。
    /// </summary>
    protected void ApplyLinearNavigation(bool isHorizontal, bool reverse)
    {
        var count = 0;

        foreach (var node in NodeList)
        {
            if (node is ComponentNode { IsDisposed: false, IsVisible: true })
                count++;
        }

        if (count is 0)
            return;

        var navOrder = new List<ComponentNode>(count);

        if (reverse)
        {
            for (var i = NodeList.Count - 1; i >= 0; i--)
            {
                if (NodeList[i] is ComponentNode { IsDisposed: false, IsVisible: true } component)
                    navOrder.Add(component);
            }
        }
        else
        {
            foreach (var node in NodeList)
            {
                if (node is ComponentNode { IsDisposed: false, IsVisible: true } component)
                    navOrder.Add(component);
            }
        }

        for (var index = 0; index < navOrder.Count; index++)
        {
            var node = navOrder[index];
            var prevNav = index is 0 ?
                              navOrder.Count - 1 + NavIndex :
                              index          - 1 + NavIndex;
            var nextNav = index == navOrder.Count - 1 ?
                              NavIndex :
                              index + 1 + NavIndex;
            var curIndex = index + NavIndex;

            node.NavIndex = curIndex;

            if (isHorizontal)
            {
                node.NavUp    = NavUp;
                node.NavDown  = NavDown;
                node.NavLeft  = prevNav;
                node.NavRight = nextNav;
            }
            else
            {
                node.NavLeft  = NavLeft;
                node.NavRight = NavRight;
                node.NavUp    = prevNav;
                node.NavDown  = nextNav;
            }
        }
    }

    /// <summary>
    ///     执行本容器的核心布局计算。
    /// </summary>
    protected abstract void RecalculateLayoutCore();

    /// <summary>
    ///     在 <see cref="NavIndex" /> 非零时执行本容器的手柄导航计算。
    /// </summary>
    protected virtual void RecalculateNavigationCore()
    {
    }

    /// <summary>
    ///     将新插入的内容子节点挂载至容器的原生节点树；子类可覆写以控制渲染层序。
    /// </summary>
    protected virtual void AttachChildNode(int index, NodeBase node) =>
        node.AttachNode(this);

    /// <summary>
    ///     子类覆写以同步维护与子节点索引绑定的扩展数据。
    /// </summary>
    protected virtual void OnChildInserted(int index, NodeBase node)
    {
    }

    /// <summary>
    ///     子类覆写以清理与子节点索引绑定的扩展数据。
    /// </summary>
    protected virtual void OnChildRemoved(int index, NodeBase node)
    {
    }

    /// <summary>
    ///     子类覆写以按新顺序重排与子节点索引绑定的扩展数据。
    /// </summary>
    protected virtual void OnChildrenReordered(int[] oldIndexOrder)
    {
    }

    /// <inheritdoc />
    protected override void Dispose
    (
        bool disposing,
        bool isNativeDestructor
    )
    {
        backgroundNode = null;
        base.Dispose(disposing, isNativeDestructor);
    }

    private void ResumeLayout()
    {
        if (suspendDepth <= 0)
            return;

        suspendDepth--;

        if (suspendDepth is 0 &&
            pendingLayoutAfterResume)
        {
            pendingLayoutAfterResume = false;
            RecalculateLayout();
        }
    }

    private sealed class SuspendScope
    (
        LayoutNode owner
    ) : IDisposable
    {
        private bool disposed;

        public void Dispose()
        {
            if (disposed)
                return;

            disposed = true;
            owner.ResumeLayout();
        }
    }

    #region 常量

    private const int   MAX_LAYOUT_PASSES = 3;
    private const float SCALE_EPSILON     = 0.0001f;

    #endregion
}
