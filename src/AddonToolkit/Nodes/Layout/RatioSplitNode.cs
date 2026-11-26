using System.Numerics;

namespace AddonToolkit.Nodes;

/// <summary>
///     根据非负权重水平分配子节点宽度，并可在相邻区域之间绘制分隔线。
/// </summary>
public sealed class RatioSplitNode : HorizontalListNode
{
    private readonly List<VerticalLineNode> separators = [];

    /// <summary>
    ///     获取或设置各区域的宽度权重；数量必须与子节点数量一致。
    /// </summary>
    public float[] Ratios
    {
        get;
        set
        {
            field = value;
            RecalculateLayout();
        }
    } = [];

    /// <summary>
    ///     获取或设置是否显示区域之间的分隔线。
    /// </summary>
    public bool ShowSeparators
    {
        get;
        set
        {
            field = value;
            RecalculateLayout();
        }
    } = true;

    /// <inheritdoc />
    protected override void OnRecalculateLayout()
    {
        var separatorCount = Math.Max(0, NodeList.Count - 1);

        while (separators.Count < separatorCount)
        {
            var separator = new VerticalLineNode { Width = SEPARATOR_WIDTH };
            separator.AttachNode(this);
            separators.Add(separator);
        }

        while (separators.Count > separatorCount)
        {
            separators[^1].Dispose();
            separators.RemoveAt(separators.Count - 1);
        }

        foreach (var separator in separators)
            separator.IsVisible = ShowSeparators;

        if (Ratios.Length != NodeList.Count ||
            Ratios.Any
            (static ratio => !float.IsFinite(ratio) ||
                             ratio < 0
            ))
            return;

        var totalWeight = Ratios.Sum();
        if (totalWeight <= 0) return;

        var separatorWidth = ShowSeparators ?
                                 SEPARATOR_WIDTH :
                                 0.0f;
        var availableWidth = Math.Max(0, Width - FirstItemSpacing - (separatorCount * (ItemSpacing + separatorWidth)));
        var position       = FirstItemSpacing;

        for (var index = 0; index < NodeList.Count; index++)
        {
            var node = NodeList[index];
            node.Size     =  new Vector2(availableWidth * (Ratios[index] / totalWeight), Height);
            node.Position =  new Vector2(position,                                       0);
            position      += node.Width;

            if (index >= separators.Count) continue;

            position                   += ItemSpacing;
            separators[index].Position =  new Vector2(position, 0);
            separators[index].Height   =  Height;
            position                   += separatorWidth;
        }
    }

    #region 常量

    private const float SEPARATOR_WIDTH = 4;

    #endregion
}
