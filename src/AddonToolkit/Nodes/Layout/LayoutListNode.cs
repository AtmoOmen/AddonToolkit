using System.Buffers;
using System.Numerics;
using FFXIVClientStructs.FFXIV.Component.GUI;
using AddonToolkit.BaseTypes;
using AddonToolkit.Enums;
using AddonToolkit.Interfaces;

namespace AddonToolkit.Nodes;

/// <summary>
///     Abstract base class for nodes that are intended to help with laying out other nodes.
/// </summary>
public abstract class LayoutListNode : LayoutNodeBase, ILayoutListNode
{
    private bool suppressRecalculateLayout;

    /// <summary>
    ///     Gets the list of nodes that this <see cref="LayoutListNode" /> is managing.
    /// </summary>
    protected List<NodeBase> NodeList { get; } = [];

    /// <summary>
    ///     获取排列子节点时消耗剩余空间的方向；重叠布局不消耗后续节点的可用空间。
    /// </summary>
    protected virtual LayoutFill LayoutDirection => LayoutFill.Disabled;

    /// <summary>
    ///     Nav index for use with setting contained nodes controller nav values.
    /// </summary>
    /// <remarks>
    ///     Must be non-zero to apply nav to contained nodes.
    /// </remarks>
    public int NavIndex { get; set; }

    /// <summary>
    ///     Get a readonly enumerable of the contained nodes of the specified type.
    /// </summary>
    /// <typeparam name="T">The NodeType to search for.</typeparam>
    /// <returns>An IEnumerable of Nodes.</returns>
    public IEnumerable<T> GetNodes<T>() where T : NodeBase => NodeList.OfType<T>();

    /// <summary>
    ///     Get a readonly list of the contained nodes.
    /// </summary>
    public IReadOnlyList<NodeBase> Nodes => NodeList;

    /// <summary>
    ///     When true, will clip the nodes contents, preventing any contained nodes
    ///     outside the area of this node from being visible.
    /// </summary>
    /// <remarks>
    ///     If a node is being partially clipped, it will be un-interactable.
    /// </remarks>
    public bool ClipListContents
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

    /// <summary>
    ///     Spacing between items, does not apply to the first item.
    /// </summary>
    public float ItemSpacing
    {
        get;
        set
        {
            field = value;
            RecalculateLayout();
        }
    }

    /// <summary>
    ///     Spacing to apply before the first item.
    /// </summary>
    public float FirstItemSpacing
    {
        get;
        set
        {
            field = value;
            RecalculateLayout();
        }
    }

    /// <summary>
    ///     Recalculates the contained layout, and controller navigation values if applicable.
    /// </summary>
    protected override void RecalculateLayoutCore()
    {
        if (suppressRecalculateLayout) return;

        var nodeCount = NodeList.Count;
        var oldSizes  = ArrayPool<Vector2>.Shared.Rent(nodeCount);

        try
        {
            var remainingWidth  = Math.Max(0, Width  - FirstItemSpacing);
            var remainingHeight = Math.Max(0, Height - FirstItemSpacing);

            for (var index = 0; index < nodeCount; index++)
            {
                var node = NodeList[index];
                oldSizes[index] = node.Size;

                if (!node.IsVisible) continue;

                if (node is ILayoutFiller filler)
                {
                    if ((filler.LayoutFill & LayoutFill.Horizontal) != 0)
                        node.Width = remainingWidth;

                    if ((filler.LayoutFill & LayoutFill.Vertical) != 0)
                        node.Height = remainingHeight;
                }

                if ((LayoutDirection & LayoutFill.Horizontal) != 0)
                    remainingWidth = Math.Max(0, remainingWidth - (node.Width * node.ScaleX) - ItemSpacing);

                if ((LayoutDirection & LayoutFill.Vertical) != 0)
                    remainingHeight = Math.Max(0, remainingHeight - (node.Height * node.ScaleY) - ItemSpacing);
            }

            OnRecalculateLayout();

            var childSizeChanged = false;

            for (var index = 0; index < Math.Min(nodeCount, NodeList.Count); index++)
            {
                var node = NodeList[index];

                if (node.Size == oldSizes[index]) continue;

                childSizeChanged = true;

                if (node is ILayoutUpdatable childLayout)
                    childLayout.RecalculateLayout();
            }

            if (childSizeChanged)
                RecalculateLayout();

            if (NavIndex is not 0)
                OnRecalculateNavigation();
        }
        finally
        {
            ArrayPool<Vector2>.Shared.Return(oldSizes);
        }
    }

    /// <summary>
    ///     An init only collection of nodes, to add a predefined amount of nodes to the list.
    ///     This is the preferred way of adding nodes.
    /// </summary>
    public ICollection<NodeBase> InitialNodes
    {
        set => AddNode(value);
    }

    /// <summary>
    ///     Adds multiple nodes to the list. Added nodes are considered to be owned by the list.
    /// </summary>
    /// <param name="nodes">The nodes to add.</param>
    public virtual void AddNode
    (
        IEnumerable<NodeBase> nodes
    )
    {
        suppressRecalculateLayout = true;

        try
        {
            foreach (var node in nodes)
                AddNode(node);
        }
        finally
        {
            suppressRecalculateLayout = false;
        }

        RecalculateLayout();
    }

    /// <summary>
    ///     Adds a single node to the list.
    /// </summary>
    /// <param name="node">Node to add.</param>
    /// <remarks>
    ///     While this function accepts a nullable node, that's just for convenience, if the node is null it will not be added.
    /// </remarks>
    public virtual void AddNode
    (
        NodeBase? node
    )
    {
        if (node is null) return;

        NodeList.Add(node);

        node.AttachNode(this);

        RecalculateLayout();
    }

    /// <summary>
    ///     Removes multiple nodes from the list. Removed nodes are disposed by the list.
    /// </summary>
    /// <param name="items">Nodes to remove.</param>
    public void RemoveNode
    (
        IEnumerable<NodeBase> items
    )
    {
        suppressRecalculateLayout = true;

        try
        {
            foreach (var node in items)
                RemoveNode(node);
        }
        finally
        {
            suppressRecalculateLayout = false;
        }

        RecalculateLayout();
    }

    /// <summary>
    ///     Remove a single node from the list. Removed nodes are disposed by the list.
    /// </summary>
    /// <param name="node">Node to remove.</param>
    public virtual void RemoveNode
    (
        NodeBase node
    )
    {
        if (!NodeList.Contains(node)) return;

        NodeList.Remove(node);
        node.Dispose();

        RecalculateLayout();
    }

    /// <summary>
    ///     Adds a dummy node to the list, a standard ResNode with no contents for spacing/positioning.
    /// </summary>
    /// <param name="size">The size of the dummy to add.</param>
    public void AddDummy
    (
        float size = 0.0f
    )
    {
        var dummyNode = new ResNode
        {
            Size = new Vector2(size, size)
        };

        AddNode(dummyNode);
    }

    /// <summary>
    ///     Removes all nodes from the list. All nodes are disposed.
    /// </summary>
    public virtual void Clear()
    {
        suppressRecalculateLayout = true;

        try
        {
            foreach (var node in NodeList.ToList())
                RemoveNode(node);
        }
        finally
        {
            suppressRecalculateLayout = false;
        }

        RecalculateLayout();
    }

    /// <summary>
    ///     Sorts the contained nodes using the provided comparison.
    /// </summary>
    /// <param name="comparison"></param>
    public void ReorderNodes
    (
        Comparison<NodeBase> comparison
    )
    {
        NodeList.Sort(comparison);
        RecalculateLayout();
    }

    /// <summary>
    ///     Function that is invoked when this node needs to rebuild its layout.
    /// </summary>
    protected abstract void OnRecalculateLayout();

    /// <summary>
    ///     Function that is invoked when this node needs to rebuild its controller navigation layout.
    /// </summary>
    protected abstract void OnRecalculateNavigation();

    /// <summary>
    ///     Adjusts the nodes properties when <see cref="RecalculateLayout" /> is invoked.
    /// </summary>
    protected virtual void AdjustNode
    (
        NodeBase node
    )
    {
    }
}
