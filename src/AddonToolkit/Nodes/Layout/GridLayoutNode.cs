using System.Buffers;
using AddonToolkit.BaseTypes;
using AddonToolkit.BaseTypes.ComponentNode;
using AddonToolkit.Classes;
using AddonToolkit.Enums;

namespace AddonToolkit.Nodes;

/// <summary>
///     支持显式行列轨道定义、自动流式填位、跨行跨列、间距与二维手柄导航的网格布局容器。
/// </summary>
public class GridLayoutNode : LayoutNode
{
    private readonly List<GridItemOptions> gridOptionList = [];
    private          List<LayoutLength>    columns        = [];
    private          List<LayoutLength>    rows           = [];

    /// <summary>
    ///     获取或设置显式列轨道定义；为空时按 <see cref="AutoColumns" /> 自动生成等权列。
    /// </summary>
    public List<LayoutLength> Columns
    {
        get => columns;
        set
        {
            columns = value;
            RequestLayout();
        }
    }

    /// <summary>
    ///     获取或设置显式行轨道定义；超出定义的行自动使用 <see cref="DefaultRowHeight" />。
    /// </summary>
    public List<LayoutLength> Rows
    {
        get => rows;
        set
        {
            rows = value;
            RequestLayout();
        }
    }

    /// <summary>
    ///     当 <see cref="Columns" /> 为空时自动生成的列数，默认为 1。
    /// </summary>
    public int AutoColumns
    {
        get;
        set
        {
            var clamped = Math.Max(1, value);

            if (field == clamped)
                return;

            field = clamped;
            RequestLayout();
        }
    } = 1;

    /// <summary>
    ///     自动列模式下每列的默认宽度策略，默认为等权 1。
    /// </summary>
    public LayoutLength DefaultColumnWidth
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            RequestLayout();
        }
    } = LayoutLength.Star;

    /// <summary>
    ///     未显式定义行轨道时使用的默认行高策略，默认为自动内容高度。
    /// </summary>
    public LayoutLength DefaultRowHeight
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            RequestLayout();
        }
    } = LayoutLength.Auto;

    /// <summary>
    ///     获取或设置相邻列之间的水平间距。
    /// </summary>
    public float ColumnSpacing
    {
        get;
        set
        {
            if (field.Equals(value))
                return;

            field = value;
            RequestLayout();
        }
    }

    /// <summary>
    ///     获取或设置相邻行之间的垂直间距。
    /// </summary>
    public float RowSpacing
    {
        get;
        set
        {
            if (field.Equals(value))
                return;

            field = value;
            RequestLayout();
        }
    }

    /// <summary>
    ///     获取或设置单元格内子节点的默认水平对齐方式，默认为拉伸填满。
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
    ///     获取或设置单元格内子节点的默认垂直对齐方式，默认为拉伸填满。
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
    ///     按网格参数添加子节点。
    /// </summary>
    public void AddNode(NodeBase? node, GridItemOptions gridOptions)
    {
        if (node is null)
            return;

        InsertNode(NodeList.Count, node, gridOptions);
    }

    /// <summary>
    ///     在指定索引处按网格参数插入子节点。
    /// </summary>
    public void InsertNode(int index, NodeBase? node, GridItemOptions gridOptions)
    {
        if (node is null)
            return;

        var clampedIndex = Math.Clamp(index, 0, NodeList.Count);
        gridOptionList.Insert(clampedIndex, gridOptions);

        using var scope = SuspendLayout();
        base.InsertNode(clampedIndex, node, gridOptions.Item);
    }

    /// <summary>
    ///     更新指定子节点的网格定位与项级参数。
    /// </summary>
    public void SetGridOptions(NodeBase node, GridItemOptions gridOptions)
    {
        var index = NodeList.IndexOf(node);

        if (index < 0)
            return;

        gridOptionList[index] = gridOptions;
        OptionList[index]     = gridOptions.Item;
        RequestLayout();
    }

    /// <summary>
    ///     获取指定子节点的网格参数。
    /// </summary>
    public GridItemOptions GetGridOptions(NodeBase node)
    {
        var index = NodeList.IndexOf(node);

        if (index < 0)
            return GridItemOptions.Default;

        return gridOptionList[index] with
        {
            Item = OptionList[index]
        };
    }

    /// <inheritdoc />
    protected override void OnChildInserted(int index, NodeBase node)
    {
        if (gridOptionList.Count < NodeList.Count)
            gridOptionList.Insert(index, GridItemOptions.Default);
    }

    /// <inheritdoc />
    protected override void OnChildRemoved(int index, NodeBase node)
    {
        if (index >= 0 &&
            index < gridOptionList.Count)
            gridOptionList.RemoveAt(index);
    }

    /// <inheritdoc />
    protected override void OnChildrenReordered(int[] oldIndexOrder)
    {
        var reordered = new List<GridItemOptions>(oldIndexOrder.Length);

        foreach (var oldIndex in oldIndexOrder)
            reordered.Add(gridOptionList[oldIndex]);

        gridOptionList.Clear();
        gridOptionList.AddRange(reordered);
    }

    /// <inheritdoc />
    protected override void RecalculateLayoutCore()
    {
        var colCount = columns.Count > 0 ?
                           columns.Count :
                           Math.Max(1, AutoColumns);
        var placements = PlaceItems(colCount, out var rowCount);

        if (placements.Count is 0)
        {
            ApplyAutoSize(0, 0);
            return;
        }

        var contentWidth  = MathF.Max(0, Width  - Padding.HorizontalTotal);
        var contentHeight = MathF.Max(0, Height - Padding.VerticalTotal);
        var autoWidth     = AutoSize.HasFlag(LayoutAutoSize.Width);
        var autoHeight    = AutoSize.HasFlag(LayoutAutoSize.Height);

        var colWidths  = ResolveTracks(colCount, columns, DefaultColumnWidth, contentWidth,  ColumnSpacing, autoWidth,  placements, true);
        var rowHeights = ResolveTracks(rowCount, rows,    DefaultRowHeight,   contentHeight, RowSpacing,    autoHeight, placements, false);

        var colStarts = ComputeTrackStarts(colWidths,  Padding.Left, ColumnSpacing, out var totalWidth);
        var rowStarts = ComputeTrackStarts(rowHeights, Padding.Top,  RowSpacing,    out var totalHeight);

        var needSecond = false;

        foreach (var placement in placements)
        {
            var node    = NodeList[placement.ChildIndex];
            var options = OptionList[placement.ChildIndex];

            var cellX = colStarts[placement.Column];
            var cellY = rowStarts[placement.Row];
            var cellW = ComputeSpanSize(colWidths,  placement.Column, placement.ColumnSpan, ColumnSpacing);
            var cellH = ComputeSpanSize(rowHeights, placement.Row,    placement.RowSpan,    RowSpacing);

            var hAlign = options.HorizontalAlign ?? DefaultHorizontalAlign;
            var vAlign = options.VerticalAlign   ?? DefaultVerticalAlign;

            var (itemW, applyW) = ResolveCellAxis
            (
                options.Width,
                hAlign,
                cellW,
                options.Margin.HorizontalTotal,
                GetEffectiveWidth(node),
                options,
                true
            );

            var (itemH, applyH) = ResolveCellAxis
            (
                options.Height,
                vAlign,
                cellH,
                options.Margin.VerticalTotal,
                GetEffectiveHeight(node),
                options,
                false
            );

            var xOffset = AlignOffset(hAlign, cellW, itemW, options.Margin.Left, options.Margin.Right);
            var yOffset = AlignOffset(vAlign, cellH, itemH, options.Margin.Top,  options.Margin.Bottom);

            var finalX = MathF.Round(cellX + xOffset) + options.Offset.X;
            var finalY = MathF.Round(cellY + yOffset) + options.Offset.Y;

            if (ApplyChildBounds(node, finalX, finalY, itemW, itemH, applyW, applyH))
                needSecond = true;
        }

        ApplyAutoSize(totalWidth, totalHeight);

        if (needSecond)
            RequestSecondPass();
    }

    /// <inheritdoc />
    protected override void RecalculateNavigationCore()
    {
        var colCount = columns.Count > 0 ?
                           columns.Count :
                           Math.Max(1, AutoColumns);
        var placements = PlaceItems(colCount, out var rowCount);

        if (placements.Count is 0 ||
            rowCount <= 0)
            return;

        var gridMap  = new int[rowCount, colCount];
        var navNodes = new List<GridNavItem>();

        for (var r = 0; r < rowCount; r++)
        {
            for (var c = 0; c < colCount; c++)
                gridMap[r, c] = -1;
        }

        foreach (var placement in placements)
        {
            if (NodeList[placement.ChildIndex] is not ComponentNode component ||
                component.IsDisposed                                          ||
                !component.IsVisible)
                continue;

            var navSlot = navNodes.Count;
            navNodes.Add(new GridNavItem(component, placement.Row, placement.Column));

            for (var r = placement.Row; r < placement.Row + placement.RowSpan; r++)
            {
                for (var c = placement.Column; c < placement.Column + placement.ColumnSpan; c++)
                {
                    if (r < rowCount &&
                        c < colCount)
                        gridMap[r, c] = navSlot;
                }
            }
        }

        if (navNodes.Count is 0)
            return;

        for (var i = 0; i < navNodes.Count; i++)
        {
            var item = navNodes[i];
            item.Node.NavIndex = NavIndex + i;
            item.Node.NavLeft  = FindNeighbor(gridMap, rowCount, colCount, item.Row, item.Column, 0,  -1, i, NavLeft);
            item.Node.NavRight = FindNeighbor(gridMap, rowCount, colCount, item.Row, item.Column, 0,  1,  i, NavRight);
            item.Node.NavUp    = FindNeighbor(gridMap, rowCount, colCount, item.Row, item.Column, -1, 0,  i, NavUp);
            item.Node.NavDown  = FindNeighbor(gridMap, rowCount, colCount, item.Row, item.Column, 1,  0,  i, NavDown);
        }
    }

    private int FindNeighbor
    (
        int[,] gridMap,
        int    rowCount,
        int    colCount,
        int    startRow,
        int    startCol,
        int    dRow,
        int    dCol,
        int    selfSlot,
        int    fallbackNav
    )
    {
        var row = startRow + dRow;
        var col = startCol + dCol;

        while (row >= 0       &&
               row < rowCount &&
               col >= 0       &&
               col < colCount)
        {
            var slot = gridMap[row, col];

            if (slot >= 0 &&
                slot != selfSlot)
                return NavIndex + slot;

            row += dRow;
            col += dCol;
        }

        return fallbackNav;
    }

    private List<CellPlacement> PlaceItems(int colCount, out int rowCount)
    {
        var placements = new List<CellPlacement>(NodeList.Count);
        var occupied   = new List<bool[]>();
        rowCount = rows.Count;

        for (var i = 0; i < NodeList.Count; i++)
        {
            if (!IsParticipatedChild(i))
                continue;

            var gridOptions = gridOptionList[i];
            var colSpan     = Math.Min(gridOptions.EffectiveColumnSpan, colCount);
            var rowSpan     = gridOptions.EffectiveRowSpan;

            var (targetRow, targetCol) = (gridOptions.Row, gridOptions.Column) switch
            {
                ({ } explicitRow, { } explicitCol) =>
                    (Math.Max(0, explicitRow), Math.Clamp(explicitCol, 0, colCount - colSpan)),
                ({ } fixedRow, null) =>
                    (Math.Max(0, fixedRow), FindFreeColumnInRow(occupied, Math.Max(0, fixedRow), colCount, colSpan, rowSpan)),
                (null, { } fixedCol) =>
                    (FindFreeRowInColumn(occupied, Math.Clamp(fixedCol, 0, colCount - colSpan), colCount, colSpan, rowSpan),
                        Math.Clamp(fixedCol, 0, colCount - colSpan)),
                _ =>
                    FindNextFreeCell(occupied, colCount, colSpan, rowSpan)
            };

            MarkOccupied(occupied, targetRow, targetCol, colCount, colSpan, rowSpan);
            rowCount = Math.Max(rowCount, targetRow + rowSpan);
            placements.Add(new CellPlacement(i, targetRow, targetCol, rowSpan, colSpan));
        }

        return placements;
    }

    private float[] ResolveTracks
    (
        int                 trackCount,
        List<LayoutLength>  definitions,
        LayoutLength        defaultLength,
        float               availableSpace,
        float               spacing,
        bool                autoSizeAxis,
        List<CellPlacement> placements,
        bool                isColumn
    )
    {
        var sizes       = new float[trackCount];
        var trackDefs   = ArrayPool<LayoutLength>.Shared.Rent(trackCount);
        var totalWeight = 0f;
        var fixedSum = trackCount > 1 ?
                           (trackCount - 1) * spacing :
                           0f;

        try
        {
            for (var t = 0; t < trackCount; t++)
            {
                var def = t < definitions.Count ?
                              definitions[t] :
                              defaultLength;
                trackDefs[t] = def;

                if (def.IsFixed)
                {
                    sizes[t] =  def.Value;
                    fixedSum += def.Value;
                }
                else if (def.IsPercent)
                {
                    var val = autoSizeAxis ?
                                  0f :
                                  availableSpace * def.Value;
                    sizes[t] =  val;
                    fixedSum += val;
                }
                else if (def.IsAuto ||
                         autoSizeAxis)
                {
                    var measured = MeasureAutoTrack(t, placements, isColumn);
                    sizes[t] =  measured;
                    fixedSum += measured;
                }
                else
                    totalWeight += def.Value;
            }

            if (!autoSizeAxis &&
                totalWeight > 0)
            {
                var remaining = MathF.Max(0, availableSpace - fixedSum);
                var cursor    = 0f;

                for (var t = 0; t < trackCount; t++)
                {
                    var def = trackDefs[t];

                    if (!def.IsWeight)
                        continue;

                    var share = remaining * (def.Value / totalWeight);
                    var start = MathF.Round(cursor);
                    var end   = MathF.Round(cursor + share);
                    sizes[t] =  MathF.Max(0, end - start);
                    cursor   += share;
                }
            }
        }
        finally
        {
            ArrayPool<LayoutLength>.Shared.Return(trackDefs);
        }

        return sizes;
    }

    private float MeasureAutoTrack(int trackIndex, List<CellPlacement> placements, bool isColumn)
    {
        var maxSize = 0f;

        foreach (var placement in placements)
        {
            var start = isColumn ?
                            placement.Column :
                            placement.Row;
            var span = isColumn ?
                           placement.ColumnSpan :
                           placement.RowSpan;

            if (span is not 1 ||
                start != trackIndex)
                continue;

            var node    = NodeList[placement.ChildIndex];
            var options = OptionList[placement.ChildIndex];
            var length = isColumn ?
                             options.Width :
                             options.Height;
            var margin = isColumn ?
                             options.Margin.HorizontalTotal :
                             options.Margin.VerticalTotal;

            float itemSize;

            if (length.IsFixed)
                itemSize = length.Value;
            else if (isColumn)
                itemSize = GetEffectiveWidth(node);
            else
                itemSize = GetEffectiveHeight(node);

            var clamped = isColumn ?
                              options.ClampWidth(itemSize) :
                              options.ClampHeight(itemSize);

            maxSize = MathF.Max(maxSize, clamped + margin);
        }

        return maxSize;
    }

    private static float[] ComputeTrackStarts(float[] trackSizes, float paddingStart, float spacing, out float totalSize)
    {
        var starts = new float[trackSizes.Length];
        var cursor = paddingStart;
        totalSize = 0f;

        for (var i = 0; i < trackSizes.Length; i++)
        {
            starts[i] =  cursor;
            cursor    += trackSizes[i];
            totalSize += trackSizes[i];

            if (i < trackSizes.Length - 1)
            {
                cursor    += spacing;
                totalSize += spacing;
            }
        }

        return starts;
    }

    private static float ComputeSpanSize(float[] trackSizes, int start, int span, float spacing)
    {
        var total = 0f;
        var end   = Math.Min(start + span, trackSizes.Length);

        for (var i = start; i < end; i++)
        {
            total += trackSizes[i];

            if (i < end - 1)
                total += spacing;
        }

        return total;
    }

    private static (float Size, bool Apply) ResolveCellAxis
    (
        LayoutLength      length,
        LayoutAlignment   alignment,
        float             cellSize,
        float             marginTotal,
        float             naturalSize,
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
            raw   = cellSize * length.Value;
            apply = true;
        }
        else if (length.IsWeight ||
                 alignment is LayoutAlignment.Stretch)
        {
            raw   = MathF.Max(0, cellSize - marginTotal);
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

    private static void EnsureOccupiedRows(List<bool[]> occupied, int requiredRows, int colCount)
    {
        while (occupied.Count < requiredRows)
            occupied.Add(new bool[colCount]);
    }

    private static bool IsAreaFree(List<bool[]> occupied, int row, int col, int colCount, int colSpan, int rowSpan)
    {
        if (col + colSpan > colCount)
            return false;

        for (var r = row; r < row + rowSpan; r++)
        {
            if (r >= occupied.Count)
                continue;

            var rowData = occupied[r];

            for (var c = col; c < col + colSpan; c++)
            {
                if (rowData[c])
                    return false;
            }
        }

        return true;
    }

    private static void MarkOccupied(List<bool[]> occupied, int row, int col, int colCount, int colSpan, int rowSpan)
    {
        EnsureOccupiedRows(occupied, row + rowSpan, colCount);
        var colEnd = Math.Min(col + colSpan, colCount);

        for (var r = row; r < row + rowSpan; r++)
        {
            for (var c = col; c < colEnd; c++)
                occupied[r][c] = true;
        }
    }

    private static int FindFreeColumnInRow(List<bool[]> occupied, int row, int colCount, int colSpan, int rowSpan)
    {
        for (var c = 0; c <= colCount - colSpan; c++)
        {
            if (IsAreaFree(occupied, row, c, colCount, colSpan, rowSpan))
                return c;
        }

        return 0;
    }

    private static int FindFreeRowInColumn(List<bool[]> occupied, int col, int colCount, int colSpan, int rowSpan)
    {
        var row = 0;

        while (!IsAreaFree(occupied, row, col, colCount, colSpan, rowSpan))
            row++;

        return row;
    }

    private static (int Row, int Column) FindNextFreeCell(List<bool[]> occupied, int colCount, int colSpan, int rowSpan)
    {
        for (var r = 0;; r++)
        {
            for (var c = 0; c <= colCount - colSpan; c++)
            {
                if (IsAreaFree(occupied, r, c, colCount, colSpan, rowSpan))
                    return (r, c);
            }
        }
    }

    private readonly record struct CellPlacement
    (
        int ChildIndex,
        int Row,
        int Column,
        int RowSpan,
        int ColumnSpan
    );

    private readonly record struct GridNavItem
    (
        ComponentNode Node,
        int           Row,
        int           Column
    );
}
