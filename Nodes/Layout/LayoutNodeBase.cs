using System.Numerics;
using AddonToolkit.Interfaces;

namespace AddonToolkit.Nodes;

/// <summary>
///     提供尺寸变化检测与重入合并的布局节点基类。
/// </summary>
public abstract class LayoutNodeBase : ResNode, ILayoutUpdatable
{
    private bool    isUpdatingLayout;
    private bool    layoutDirty;
    private Vector2 lastLayoutSize;

    /// <summary>
    ///     按当前尺寸重算布局；嵌套请求会合并为本次计算结束前的补充更新。
    /// </summary>
    public void RecalculateLayout()
    {
        if (isUpdatingLayout)
        {
            layoutDirty = true;
            return;
        }

        isUpdatingLayout = true;

        try
        {
            RecalculateLayoutCore();

            if (layoutDirty)
            {
                layoutDirty = false;
                RecalculateLayoutCore();
            }
        }
        finally
        {
            layoutDirty      = false;
            isUpdatingLayout = false;
        }
    }

    /// <summary>
    ///     执行本节点的实际布局计算。
    /// </summary>
    protected abstract void RecalculateLayoutCore();

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();

        if (Size == lastLayoutSize) return;

        lastLayoutSize = Size;
        RecalculateLayout();
    }
}
