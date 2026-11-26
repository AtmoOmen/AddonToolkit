using System.Numerics;
using AddonToolkit.Enums;
using AddonToolkit.Interfaces;

namespace AddonToolkit.Nodes;

/// <summary>
///     将所有子节点放置在原点，并使其尺寸与容器保持一致。
/// </summary>
public sealed class FittedContentNode : LayoutListNode, ILayoutFiller
{
    /// <inheritdoc />
    public LayoutFill LayoutFill { get; set; } = LayoutFill.Both;

    /// <inheritdoc />
    protected override void OnRecalculateLayout()
    {
        foreach (var node in NodeList)
        {
            node.Size     = Size;
            node.Position = Vector2.Zero;
        }
    }

    /// <inheritdoc />
    protected override void OnRecalculateNavigation()
    {
    }
}
