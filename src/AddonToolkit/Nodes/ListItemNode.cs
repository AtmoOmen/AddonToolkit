using System.Numerics;
using AddonToolkit.Classes;
using AddonToolkit.Enums;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Nodes;

public abstract class ListItemNode<T> : LayerLayoutNode
{
    private readonly CustomComponentNode? navFocusNode;

    private T? itemData;

    protected ListItemNode(bool enableFocusNav = true)
    {
        using var scope = SuspendLayout();

        HoveredBackgroundNode = new NineGridNode
        {
            TexturePath        = LIST_ITEM_TEXTURE,
            TextureCoordinates = new Vector2(0.0f,  22.0f),
            TextureSize        = new Vector2(64.0f, 22.0f),
            TopOffset          = 6.0f,
            BottomOffset       = 6.0f,
            LeftOffset         = 16.0f,
            RightOffset        = 1.0f,
            IsVisible          = false
        };
        AddNode
        (
            HoveredBackgroundNode,
            new LayoutItemOptions
            {
                Margin = -3.0f
            }
        );

        SelectedBackgroundNode = new NineGridNode
        {
            TexturePath        = LIST_ITEM_TEXTURE,
            TextureCoordinates = Vector2.Zero,
            TextureSize        = new Vector2(64.0f, 22.0f),
            TopOffset          = 6.0f,
            BottomOffset       = 6.0f,
            LeftOffset         = 16.0f,
            RightOffset        = 1.0f,
            IsVisible          = false
        };
        AddNode
        (
            SelectedBackgroundNode,
            new LayoutItemOptions
            {
                Margin = -3.0f
            }
        );

        if (enableFocusNav)
        {
            navFocusNode = new CustomComponentNode
            {
                Size         = Vector2.Zero,
                OnSelected   = OnNavSelected,
                OnHoverStart = OnNavHoverStart,
                OnHoverEnd   = OnNavHoverEnd
            };
            AddNode
            (
                navFocusNode,
                new LayoutItemOptions
                {
                    HorizontalAlign = LayoutAlignment.Start,
                    VerticalAlign   = LayoutAlignment.Center,
                    Offset          = new Vector2(2.0f, 0.0f)
                }
            );
        }

        AddEvent
        (
            AtkEventType.MouseOver,
            () =>
            {
                if (!IsSelected &&
                    EnableHighlight)
                    IsHovered = true;
            }
        );

        AddEvent
        (
            AtkEventType.MouseDown,
            () =>
            {
                if (!EnableSelection)
                    return;

                IsSelected = !IsSelected;
                OnClick?.Invoke(this);
            }
        );

        AddEvent(AtkEventType.MouseOut, () => IsHovered = false);
        AddDrawFlags(DrawFlags.ClickableCursor);
    }

    public NineGridNode HoveredBackgroundNode { get; }

    public NineGridNode SelectedBackgroundNode { get; }

    public Action<ListItemNode<T>>? OnClick
    {
        get;
        set
        {
            field               = value;
            ShowClickableCursor = value is not null && EnableSelection;
        }
    }

    public Action? OnStateChanged { get; set; }

    public bool EnableSelection
    {
        get;
        set
        {
            field               = value;
            ShowClickableCursor = value;
        }
    } = true;

    public bool EnableHighlight { get; set; } = true;

    public bool IsHovered
    {
        get => HoveredBackgroundNode.IsVisible;
        set
        {
            if (IsHovered == value)
                return;

            HoveredBackgroundNode.IsVisible = value;
            OnStateChanged?.Invoke();
        }
    }

    public bool IsSelected
    {
        get => SelectedBackgroundNode.IsVisible;
        set
        {
            if (IsSelected == value)
                return;

            SelectedBackgroundNode.IsVisible = value;

            if (value)
                HoveredBackgroundNode.IsVisible = false;

            OnStateChanged?.Invoke();
        }
    }

    public T? ItemData
    {
        get => itemData;
        set
        {
            if (value is not null)
            {
                var shouldUpdate = !HasItemData ||
                                   !itemData.AreEqual(value);
                itemData    = value;
                HasItemData = true;
                IsVisible   = true;

                if (shouldUpdate)
                    SetNodeData(value);
            }
            else
                ClearData();
        }
    }

    public bool HasItemData { get; private set; }

    public bool InteractionsDisabled { get; private set; }

    public object? ReferenceData { get; set; }

    public void ClearData()
    {
        itemData    = default;
        HasItemData = false;
        IsVisible   = false;
    }

    public void Refresh()
    {
        if (HasItemData &&
            itemData is not null)
            SetNodeData(itemData);
    }

    public virtual void Update() { }

    public virtual void ProcessNav
    (
        int index,
        int up,
        int down,
        int left,
        int right
    )
    {
        if (navFocusNode is null)
            return;

        navFocusNode.NavIndex = index;
        navFocusNode.NavUp    = up;
        navFocusNode.NavDown  = down;
        navFocusNode.NavLeft  = left;
        navFocusNode.NavRight = right;
    }

    protected abstract void SetNodeData(T itemData);

    protected virtual void OnNavSelected()
    {
        IsSelected = !IsSelected;
        OnClick?.Invoke(this);
    }

    protected virtual void OnNavHoverStart() { }

    protected virtual void OnNavHoverEnd() { }

    protected void DisableInteractions()
    {
        InteractionsDisabled = true;
        EnableSelection      = false;
        EnableHighlight      = false;

        RemoveEvent(AtkEventType.MouseOver);
        RemoveEvent(AtkEventType.MouseOut);
        RemoveEvent(AtkEventType.MouseDown);
        RemoveNodeFlags(NodeFlags.HasCollision);
        RemoveDrawFlags(DrawFlags.ClickableCursor);
    }

    #region 常量

    private const string LIST_ITEM_TEXTURE = "ui/uld/ListItemA.tex";

    #endregion
}
