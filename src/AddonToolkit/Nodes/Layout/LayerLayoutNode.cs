using AddonToolkit.BaseTypes;
using AddonToolkit.Classes;
using AddonToolkit.Enums;

namespace AddonToolkit.Nodes;

/// <summary>
///     在同一容器矩形内叠放多个子节点的布局容器，支持逻辑层序、外框/内容区参照分离、自适应两阶段收敛与对齐定位。
/// </summary>
public unsafe class LayerLayoutNode : LayoutNode
{
    private readonly List<LayerItemOptions> layerOptionList = [];

    /// <summary>
    ///     获取或设置子节点的默认水平对齐方式，默认为拉伸填满。
    /// </summary>
    public LayoutAlignment DefaultHorizontalAlign
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            RequestLayout();
        }
    } = LayoutAlignment.Stretch;

    /// <summary>
    ///     获取或设置子节点的默认垂直对齐方式，默认为拉伸填满。
    /// </summary>
    public LayoutAlignment DefaultVerticalAlign
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            RequestLayout();
        }
    } = LayoutAlignment.Stretch;

    /// <summary>
    ///     按叠放参数添加子节点。
    /// </summary>
    public void AddNode(NodeBase? node, LayerItemOptions layerOptions)
    {
        if (node is null)
            return;

        InsertNode(NodeList.Count, node, layerOptions);
    }

    /// <summary>
    ///     在指定索引处按叠放参数插入子节点。
    /// </summary>
    public void InsertNode(int index, NodeBase? node, LayerItemOptions layerOptions)
    {
        if (node is null)
            return;

        var clampedIndex = Math.Clamp(index, 0, NodeList.Count);
        layerOptionList.Insert(clampedIndex, layerOptions);

        using var scope = SuspendLayout();
        base.InsertNode(clampedIndex, node, layerOptions.Item);
    }

    /// <summary>
    ///     更新指定子节点的叠放与项级参数。
    /// </summary>
    public void SetLayerOptions(NodeBase node, LayerItemOptions layerOptions)
    {
        var index = NodeList.IndexOf(node);

        if (index < 0)
            return;

        var zOrderChanged = layerOptionList[index].ZIndex != layerOptions.ZIndex;
        layerOptionList[index] = layerOptions;
        OptionList[index]      = layerOptions.Item;

        if (zOrderChanged)
            SyncNativeChildOrder();

        RequestLayout();
    }

    /// <summary>
    ///     基于当前配置更新指定子节点的叠放与项级参数。
    /// </summary>
    public void UpdateLayerOptions(NodeBase node, Func<LayerItemOptions, LayerItemOptions> updater)
    {
        var index = NodeList.IndexOf(node);

        if (index < 0)
            return;

        var current = GetLayerOptionsAt(index);
        var updated = updater(current);

        if (current == updated)
            return;

        SetLayerOptions(node, updated);
    }

    /// <summary>
    ///     获取指定子节点的叠放参数。
    /// </summary>
    public LayerItemOptions GetLayerOptions(NodeBase node)
    {
        var index = NodeList.IndexOf(node);

        return index < 0 ?
                   LayerItemOptions.Default :
                   GetLayerOptionsAt(index);
    }

    /// <summary>
    ///     设置指定子节点的逻辑叠放层序并同步渲染顺序。
    /// </summary>
    public void SetZIndex(NodeBase node, int zIndex)
    {
        var index = NodeList.IndexOf(node);

        if (index < 0)
            return;

        if (layerOptionList[index].ZIndex == zIndex)
            return;

        layerOptionList[index] = layerOptionList[index] with
        {
            ZIndex = zIndex
        };
        SyncNativeChildOrder();
    }

    /// <summary>
    ///     将指定子节点提升至当前所有内容子节点的最顶层渲染。
    /// </summary>
    public void BringToFront(NodeBase node)
    {
        var index = NodeList.IndexOf(node);

        if (index          < 0 ||
            NodeList.Count <= 1)
            return;

        var maxOtherZ = int.MinValue;

        for (var i = 0; i < layerOptionList.Count; i++)
        {
            if (i == index)
                continue;

            maxOtherZ = Math.Max(maxOtherZ, layerOptionList[i].ZIndex);
        }

        var currentLayer = layerOptionList[index];
        var targetZ      = Math.Max(currentLayer.ZIndex, maxOtherZ);

        if (index               == NodeList.Count - 1 &&
            currentLayer.ZIndex == targetZ)
            return;

        var currentItem = OptionList[index];
        NodeList.RemoveAt(index);
        OptionList.RemoveAt(index);
        layerOptionList.RemoveAt(index);

        NodeList.Add(node);
        OptionList.Add(currentItem);
        layerOptionList.Add(currentLayer with { ZIndex = targetZ });

        SyncNativeChildOrder();
    }

    /// <summary>
    ///     将指定子节点沉降至当前所有内容子节点的最底层渲染（仍位于背景节点之上）。
    /// </summary>
    public void SendToBack(NodeBase node)
    {
        var index = NodeList.IndexOf(node);

        if (index          < 0 ||
            NodeList.Count <= 1)
            return;

        var minOtherZ = int.MaxValue;

        for (var i = 0; i < layerOptionList.Count; i++)
        {
            if (i == index)
                continue;

            minOtherZ = Math.Min(minOtherZ, layerOptionList[i].ZIndex);
        }

        var currentLayer = layerOptionList[index];
        var targetZ      = Math.Min(currentLayer.ZIndex, minOtherZ);

        if (index is 0 &&
            currentLayer.ZIndex == targetZ)
            return;

        var currentItem = OptionList[index];
        NodeList.RemoveAt(index);
        OptionList.RemoveAt(index);
        layerOptionList.RemoveAt(index);

        NodeList.Insert(0, node);
        OptionList.Insert(0, currentItem);
        layerOptionList.Insert(0, currentLayer with { ZIndex = targetZ });

        SyncNativeChildOrder();
    }

    /// <inheritdoc />
    protected override void AttachChildNode(int index, NodeBase node)
    {
        NodeBase? prevNode      = null;
        var       prevIndex     = -1;
        var       hasAfterChild = false;

        for (var i = 0; i < NodeList.Count; i++)
        {
            if (i == index)
                continue;

            var sibling = NodeList[i];

            if (sibling.IsDisposed ||
                sibling.ParentNode != this)
                continue;

            if (CompareRenderOrder(i, index) < 0)
            {
                if (prevIndex                        < 0 ||
                    CompareRenderOrder(i, prevIndex) > 0)
                {
                    prevIndex = i;
                    prevNode  = sibling;
                }
            }
            else
                hasAfterChild = true;
        }

        if (prevNode is not null)
        {
            if (hasAfterChild)
                node.AttachNode(prevNode, NodePosition.AfterTarget);
            else
                node.AttachNode(this);

            return;
        }

        if (BackgroundNode is { IsDisposed: false } background &&
            background.ParentNode == this)
        {
            node.AttachNode(background, NodePosition.AfterTarget);
            return;
        }

        node.AttachNode(this, NodePosition.AsFirstChild);
    }

    /// <inheritdoc />
    protected override void OnChildInserted(int index, NodeBase node)
    {
        if (layerOptionList.Count < NodeList.Count)
            layerOptionList.Insert(index, LayerItemOptions.Default);
    }

    /// <inheritdoc />
    protected override void OnChildRemoved(int index, NodeBase node)
    {
        if (index >= 0 &&
            index < layerOptionList.Count)
            layerOptionList.RemoveAt(index);
    }

    /// <inheritdoc />
    protected override void OnChildrenReordered(int[] oldIndexOrder)
    {
        var reordered = new List<LayerItemOptions>(oldIndexOrder.Length);

        foreach (var oldIndex in oldIndexOrder)
            reordered.Add(layerOptionList[oldIndex]);

        layerOptionList.Clear();
        layerOptionList.AddRange(reordered);

        SyncNativeChildOrder();
    }

    /// <inheritdoc />
    protected override void RecalculateLayoutCore()
    {
        var autoWidth  = AutoSize.HasFlag(LayoutAutoSize.Width);
        var autoHeight = AutoSize.HasFlag(LayoutAutoSize.Height);
        var needSecond = false;

        if (autoWidth ||
            autoHeight)
            needSecond |= MeasureAndApplyAutoSize(autoWidth, autoHeight);

        needSecond |= ArrangeChildren(autoWidth, autoHeight);

        if (needSecond)
            RequestSecondPass();
    }

    private bool MeasureAndApplyAutoSize(bool autoWidth, bool autoHeight)
    {
        var contentWidth     = MathF.Max(0, Width  - Padding.HorizontalTotal);
        var contentHeight    = MathF.Max(0, Height - Padding.VerticalTotal);
        var maxContentWidth  = 0f;
        var maxContentHeight = 0f;
        var needSecond       = false;

        for (var i = 0; i < NodeList.Count; i++)
        {
            if (!IsParticipatedChild(i))
                continue;

            var layerOptions = layerOptionList[i];

            if (layerOptions.ExcludeFromAutoSize)
                continue;

            var node    = NodeList[i];
            var options = OptionList[i];
            var hAlign  = options.HorizontalAlign ?? DefaultHorizontalAlign;
            var vAlign  = options.VerticalAlign   ?? DefaultVerticalAlign;

            var availWidth = layerOptions.IgnorePadding ?
                                 Width :
                                 contentWidth;
            var availHeight = layerOptions.IgnorePadding ?
                                  Height :
                                  contentHeight;

            var (targetWidth, applyWidth) = ResolveAxis
            (
                options.Width,
                hAlign,
                availWidth,
                options.Margin.HorizontalTotal,
                GetEffectiveWidth(node),
                !autoWidth,
                !autoWidth,
                options,
                true
            );

            var (targetHeight, applyHeight) = ResolveAxis
            (
                options.Height,
                vAlign,
                availHeight,
                options.Margin.VerticalTotal,
                GetEffectiveHeight(node),
                !autoHeight,
                !autoHeight,
                options,
                false
            );

            if ((applyWidth ||
                 applyHeight) &&
                ApplyChildBounds(node, node.X, node.Y, targetWidth, targetHeight, applyWidth, applyHeight))
                needSecond = true;

            var actualW = GetEffectiveWidth(node)  + options.Margin.HorizontalTotal;
            var actualH = GetEffectiveHeight(node) + options.Margin.VerticalTotal;

            if (layerOptions.IgnorePadding)
            {
                actualW = MathF.Max(0, actualW - Padding.HorizontalTotal);
                actualH = MathF.Max(0, actualH - Padding.VerticalTotal);
            }

            maxContentWidth  = MathF.Max(maxContentWidth,  actualW);
            maxContentHeight = MathF.Max(maxContentHeight, actualH);
        }

        ApplyAutoSize(maxContentWidth, maxContentHeight);
        return needSecond;
    }

    private bool ArrangeChildren(bool autoWidth, bool autoHeight)
    {
        var contentWidth  = MathF.Max(0, Width  - Padding.HorizontalTotal);
        var contentHeight = MathF.Max(0, Height - Padding.VerticalTotal);
        var needSecond    = false;

        for (var i = 0; i < NodeList.Count; i++)
        {
            if (!IsParticipatedChild(i))
                continue;

            var node         = NodeList[i];
            var options      = OptionList[i];
            var layerOptions = layerOptionList[i];
            var hAlign       = options.HorizontalAlign ?? DefaultHorizontalAlign;
            var vAlign       = options.VerticalAlign   ?? DefaultVerticalAlign;

            var originX = layerOptions.IgnorePadding ?
                              0f :
                              Padding.Left;
            var originY = layerOptions.IgnorePadding ?
                              0f :
                              Padding.Top;
            var availWidth = layerOptions.IgnorePadding ?
                                 Width :
                                 contentWidth;
            var availHeight = layerOptions.IgnorePadding ?
                                  Height :
                                  contentHeight;

            var allowStretchW = !autoWidth ||
                                layerOptions.ExcludeFromAutoSize;
            var allowStretchH = !autoHeight ||
                                layerOptions.ExcludeFromAutoSize;

            var (targetWidth, applyWidth) = ResolveAxis
            (
                options.Width,
                hAlign,
                availWidth,
                options.Margin.HorizontalTotal,
                GetEffectiveWidth(node),
                true,
                allowStretchW,
                options,
                true
            );

            var (targetHeight, applyHeight) = ResolveAxis
            (
                options.Height,
                vAlign,
                availHeight,
                options.Margin.VerticalTotal,
                GetEffectiveHeight(node),
                true,
                allowStretchH,
                options,
                false
            );

            var xOffset = AlignOffset(hAlign, availWidth,  targetWidth,  options.Margin.Left, options.Margin.Right);
            var yOffset = AlignOffset(vAlign, availHeight, targetHeight, options.Margin.Top,  options.Margin.Bottom);

            var finalX = MathF.Round(originX + xOffset) + options.Offset.X;
            var finalY = MathF.Round(originY + yOffset) + options.Offset.Y;

            if (ApplyChildBounds(node, finalX, finalY, targetWidth, targetHeight, applyWidth, applyHeight))
                needSecond = true;
        }

        return needSecond;
    }

    private LayerItemOptions GetLayerOptionsAt(int index) =>
        layerOptionList[index] with
        {
            Item = OptionList[index]
        };

    private int CompareRenderOrder(int leftIndex, int rightIndex)
    {
        var zCompare = layerOptionList[leftIndex].ZIndex.CompareTo(layerOptionList[rightIndex].ZIndex);

        return zCompare is not 0 ?
                   zCompare :
                   leftIndex.CompareTo(rightIndex);
    }

    private void SyncNativeChildOrder()
    {
        if (IsDisposed ||
            NodeList.Count <= 1)
            return;

        var activeIndices = new List<int>(NodeList.Count);

        for (var i = 0; i < NodeList.Count; i++)
        {
            var node = NodeList[i];

            if (!node.IsDisposed &&
                node.ParentNode == this)
                activeIndices.Add(i);
        }

        if (activeIndices.Count <= 1)
            return;

        activeIndices.Sort(CompareRenderOrder);

        if (IsNativeChildOrderMatching(activeIndices))
            return;

        foreach (var idx in activeIndices)
            NodeList[idx].DetachNode();

        foreach (var idx in activeIndices)
            NodeList[idx].AttachNode(this);
    }

    private bool IsNativeChildOrderMatching(List<int> desiredIndices)
    {
        if (ResNode is null)
            return true;

        var backgroundPtr = BackgroundNode is { IsDisposed: false } bg ?
                                bg.ResNode :
                                null;
        var current = ResNode->ChildNode;
        var matched = 0;

        while (current is not null)
        {
            if (current != backgroundPtr)
            {
                if (matched                                   >= desiredIndices.Count ||
                    NodeList[desiredIndices[matched]].ResNode != current)
                    return false;

                matched++;
            }

            current = current->PrevSiblingNode;
        }

        return matched == desiredIndices.Count;
    }

    private static (float Size, bool Apply) ResolveAxis
    (
        LayoutLength      length,
        LayoutAlignment   alignment,
        float             available,
        float             marginTotal,
        float             naturalSize,
        bool              allowRelativeSize,
        bool              allowStretch,
        LayoutItemOptions options,
        bool              isWidth
    )
    {
        var (raw, apply) = length switch
        {
            { IsFixed: true }                          => (length.Value, true),
            { IsPercent: true } when allowRelativeSize => (available * length.Value, true),
            _ when (allowRelativeSize &&
                    length.IsWeight) ||
                   (allowStretch &&
                    alignment is LayoutAlignment.Stretch) => (MathF.Max(0, available - marginTotal), true),
            _ => (naturalSize, false)
        };

        var clamped = isWidth ?
                          options.ClampWidth(raw) :
                          options.ClampHeight(raw);

        if (!apply &&
            !clamped.Equals(naturalSize))
            apply = true;

        return (clamped, apply);
    }
}
