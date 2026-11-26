using FFXIVClientStructs.FFXIV.Component.GUI;
using AddonToolkit.BaseTypes.ComponentNode;
using Lumina.Text.ReadOnly;

namespace AddonToolkit.Nodes.Simplified;

/// <summary>
///     A simplified implementation of a <see cref="ComponentNode" />
/// </summary>
public class SimpleComponentNode : ComponentNode<AtkComponentBase, AtkUldComponentDataBase>
{
    /// <summary>
    ///     Initializes a new instance of <see cref="SimpleComponentNode" />
    /// </summary>
    public SimpleComponentNode()
        => InitializeComponentEvents();

    /// <inheritdoc />
    public override ReadOnlySeString TextTooltip
    {
        get => CollisionNode.TextTooltip;
        set => CollisionNode.TextTooltip = value;
    }
}
