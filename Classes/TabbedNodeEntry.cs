using AddonToolkit.BaseTypes;

namespace AddonToolkit.Classes;

/// <summary>
///     A tabbed node data entry for use with <see cref="AddonToolkit.Nodes.TabbedVerticalListNode" />
/// </summary>
public record TabbedNodeEntry<T>
(
    T   Node,
    int Tab
) where T : NodeBase;
