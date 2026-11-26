using System.Numerics;
using AddonToolkit.BaseTypes;
using AddonToolkit.Interfaces;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Nodes;

/// <summary>
///     为任意节点提供垂直或水平滚动与裁剪能力的容器节点。
/// </summary>
public class ScrollingNode<T> : ResNode, ILayoutUpdatable where T : NodeBase, new()
{
    private bool isUpdatingScrollLayout;

    /// <summary>
    ///     创建带默认内容节点的滚动容器。
    /// </summary>
    public ScrollingNode() : this
    (
        new T
        {
            NodeFlags = NodeFlags.AnchorTop  |
                        NodeFlags.AnchorLeft |
                        NodeFlags.Visible    |
                        NodeFlags.Enabled    |
                        NodeFlags.EmitsEvents
        }
    )
    {
    }

    /// <summary>
    ///     使用已构造的内容节点创建滚动容器，容器负责该节点的挂载与释放。
    /// </summary>
    public unsafe ScrollingNode(T contentNode)
    {
        ClippingContentNode = new ResNode
        {
            NodeFlags = NodeFlags.AnchorTop  |
                        NodeFlags.AnchorLeft |
                        NodeFlags.Visible    |
                        NodeFlags.Enabled    |
                        NodeFlags.Clip       |
                        NodeFlags.EmitsEvents
        };
        ClippingContentNode.AttachNode(this);

        ScrollingCollisionNode = new CollisionNode
        {
            NodeFlags = NodeFlags.AnchorTop      |
                        NodeFlags.AnchorLeft     |
                        NodeFlags.Visible        |
                        NodeFlags.Enabled        |
                        NodeFlags.HasCollision   |
                        NodeFlags.RespondToMouse |
                        NodeFlags.EmitsEvents
        };
        ScrollingCollisionNode.AttachNode(ClippingContentNode);

        ContentNode = contentNode;
        ContentNode.AttachNode(ClippingContentNode);
        ContentNode.OnSizeUpdated += HandleContentSizeUpdated;

        ScrollBarNode = new ScrollBarNode
        {
            NodeFlags = NodeFlags.AnchorTop      |
                        NodeFlags.AnchorLeft     |
                        NodeFlags.AnchorBottom   |
                        NodeFlags.Visible        |
                        NodeFlags.Enabled        |
                        NodeFlags.RespondToMouse |
                        NodeFlags.EmitsEvents,
            IsAcceptingMouseWheelEvents = true
        };
        ScrollBarNode.AttachNode(this);

        ClippingContentNode.AddLinkedEvent(ScrollBarNode, 5, AtkEventType.MouseWheel);
        ScrollingCollisionNode.AddLinkedEvent(ScrollBarNode, 5, AtkEventType.MouseWheel);
        ContentNode.AddLinkedEvent(ScrollBarNode, 5, AtkEventType.MouseWheel);
    }

    /// <summary>
    ///     内部滚动碰撞节点。
    /// </summary>
    public CollisionNode ScrollingCollisionNode { get; }

    /// <summary>
    ///     内部裁剪容器节点。
    /// </summary>
    public ResNode ClippingContentNode { get; }

    /// <summary>
    ///     内部滚动条节点。
    /// </summary>
    public ScrollBarNode ScrollBarNode { get; }

    /// <summary>
    ///     滚动容器承载的内容节点。
    /// </summary>
    public T ContentNode { get; }

    /// <summary>
    ///     内容未超出滚动区域时是否自动隐藏滚动条。
    /// </summary>
    public bool AutoHideScrollBar
    {
        get => ScrollBarNode.HideWhenDisabled;
        set => ScrollBarNode.HideWhenDisabled = value;
    }

    /// <summary>
    ///     单次滚轮滚动的像素步长。
    /// </summary>
    public int ScrollSpeed
    {
        get => ScrollBarNode.ScrollSpeed;
        set => ScrollBarNode.ScrollSpeed = value;
    }

    /// <summary>
    ///     获取或设置是否为水平滚动模式。
    /// </summary>
    public bool IsHorizontalMode
    {
        get => ScrollBarNode.IsHorizontalMode;
        set
        {
            if (ScrollBarNode.IsHorizontalMode == value)
                return;

            ScrollBarNode.IsHorizontalMode = value;
            RecalculateLayout();
        }
    }

    /// <summary>
    ///     滚动至起始位置。
    /// </summary>
    public void ScrollToStart() =>
        ScrollBarNode.ScrollPosition = 0;

    /// <summary>
    ///     滚动至末尾位置。
    /// </summary>
    public void ScrollToEnd() =>
        ScrollBarNode.ScrollPosition = ScrollBarNode.ScrollMaxPosition;

    /// <summary>
    ///     滚动至顶部。
    /// </summary>
    public void ScrollToTop() =>
        ScrollBarNode.ScrollPosition = 0;

    /// <summary>
    ///     滚动至底部。
    /// </summary>
    public void ScrollToBottom() =>
        ScrollBarNode.ScrollPosition = ScrollBarNode.ScrollMaxPosition;

    /// <summary>
    ///     重新计算容器尺寸与滚动条参数。
    /// </summary>
    public void RecalculateSizes() =>
        RecalculateLayout();

    /// <inheritdoc />
    public void RecalculateLayout()
    {
        if (isUpdatingScrollLayout ||
            IsDisposed)
            return;

        isUpdatingScrollLayout = true;

        try
        {
            ClippingContentNode.Size    = Size;
            ScrollingCollisionNode.Size = Size;

            var oldPosition = ScrollBarNode.ScrollPosition;
            ScrollBarNode.ScrollPosition = 0;

            if (IsHorizontalMode)
            {
                ScrollBarNode.Size     = new Vector2(Width, SCROLL_BAR_THICKNESS);
                ScrollBarNode.Position = new Vector2(0,     Height - SCROLL_BAR_THICKNESS);
            }
            else
            {
                ScrollBarNode.Size     = new Vector2(SCROLL_BAR_THICKNESS,         Height);
                ScrollBarNode.Position = new Vector2(Width - SCROLL_BAR_THICKNESS, 0);
            }

            if (IsHorizontalMode)
                ContentNode.Height = Height;
            else
                ContentNode.Width = Width;

            if (ContentNode is ILayoutUpdatable layoutNode)
                layoutNode.RecalculateLayout();

            ScrollBarNode.SetContentNodes(ContentNode, ScrollingCollisionNode);

            if (!IsHorizontalMode &&
                ScrollBarNode.IsVisible)
            {
                ContentNode.Width = MathF.Max(0, Width - ScrollBarNode.Width - SCROLL_BAR_GAP);

                if (ContentNode is ILayoutUpdatable layoutWithBar)
                    layoutWithBar.RecalculateLayout();

                ScrollBarNode.SetContentNodes(ContentNode, ScrollingCollisionNode);
            }

            ScrollBarNode.ScrollPosition = Math.Clamp(oldPosition, 0, ScrollBarNode.ScrollMaxPosition);
        }
        finally
        {
            isUpdatingScrollLayout = false;
        }
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();
        RecalculateLayout();
    }

    private void HandleContentSizeUpdated()
    {
        if (isUpdatingScrollLayout ||
            IsDisposed)
            return;

        RecalculateLayout();
    }

    #region 常量

    private const float SCROLL_BAR_THICKNESS = 8;
    private const float SCROLL_BAR_GAP       = 2;

    #endregion
}
