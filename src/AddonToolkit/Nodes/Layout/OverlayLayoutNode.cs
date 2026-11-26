using AddonToolkit.Classes;
using AddonToolkit.Enums;

namespace AddonToolkit.Nodes;

/// <summary>
///     在同一容器矩形内叠放并按对齐、拉伸、边距与偏移定位多个子节点的布局容器。
/// </summary>
public class OverlayLayoutNode : LayoutNode
{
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

    /// <inheritdoc />
    protected override void RecalculateLayoutCore()
    {
        var contentWidth  = MathF.Max(0, Width  - Padding.HorizontalTotal);
        var contentHeight = MathF.Max(0, Height - Padding.VerticalTotal);
        var autoWidth     = AutoSize.HasFlag(LayoutAutoSize.Width);
        var autoHeight    = AutoSize.HasFlag(LayoutAutoSize.Height);

        var maxContentWidth  = 0f;
        var maxContentHeight = 0f;
        var needSecond       = false;

        for (var i = 0; i < NodeList.Count; i++)
        {
            if (!IsParticipatedChild(i))
                continue;

            var node    = NodeList[i];
            var options = OptionList[i];
            var hAlign  = options.HorizontalAlign ?? DefaultHorizontalAlign;
            var vAlign  = options.VerticalAlign   ?? DefaultVerticalAlign;

            var (targetWidth, applyWidth) = ResolveAxis
            (
                options.Width,
                hAlign,
                contentWidth,
                options.Margin.HorizontalTotal,
                GetEffectiveWidth(node),
                autoWidth,
                options,
                true
            );

            var (targetHeight, applyHeight) = ResolveAxis
            (
                options.Height,
                vAlign,
                contentHeight,
                options.Margin.VerticalTotal,
                GetEffectiveHeight(node),
                autoHeight,
                options,
                false
            );

            var xOffset = AlignOffset(hAlign, contentWidth,  targetWidth,  options.Margin.Left, options.Margin.Right);
            var yOffset = AlignOffset(vAlign, contentHeight, targetHeight, options.Margin.Top,  options.Margin.Bottom);

            var finalX = MathF.Round(Padding.Left + xOffset) + options.Offset.X;
            var finalY = MathF.Round(Padding.Top  + yOffset) + options.Offset.Y;

            if (ApplyChildBounds(node, finalX, finalY, targetWidth, targetHeight, applyWidth, applyHeight))
                needSecond = true;

            var actualW = GetEffectiveWidth(node);
            var actualH = GetEffectiveHeight(node);

            maxContentWidth  = MathF.Max(maxContentWidth,  actualW + options.Margin.HorizontalTotal);
            maxContentHeight = MathF.Max(maxContentHeight, actualH + options.Margin.VerticalTotal);
        }

        ApplyAutoSize(maxContentWidth, maxContentHeight);

        if (needSecond)
            RequestSecondPass();
    }

    private static (float Size, bool Apply) ResolveAxis
    (
        LayoutLength      length,
        LayoutAlignment   alignment,
        float             available,
        float             marginTotal,
        float             naturalSize,
        bool              isAutoSizeContainer,
        LayoutItemOptions options,
        bool              isWidth
    )
    {
        float raw;
        bool  apply;

        if (length.IsFixed)
        {
            raw   = length.Value;
            apply = true;
        }
        else if (length.IsPercent)
        {
            raw   = available * length.Value;
            apply = true;
        }
        else if (!isAutoSizeContainer &&
                 (length.IsWeight ||
                  alignment is LayoutAlignment.Stretch))
        {
            raw   = MathF.Max(0, available - marginTotal);
            apply = true;
        }
        else
        {
            raw   = naturalSize;
            apply = false;
        }

        var clamped = isWidth ?
                          options.ClampWidth(raw) :
                          options.ClampHeight(raw);

        if (!apply &&
            !clamped.Equals(naturalSize))
            apply = true;

        return (clamped, apply);
    }
}
