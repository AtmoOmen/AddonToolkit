using FFXIVClientStructs.FFXIV.Component.GUI;
using AddonToolkit.BaseTypes;
using AddonToolkit.Controllers;

namespace AddonToolkit.Internal.Classes;

/// <summary>
///     Records information for use with <see cref="NativeListController{T}" />.
/// </summary>
internal unsafe class ListNodeEntry
(
    NodeBase                      node,
    AtkComponentListItemRenderer* renderer
)
{
    public readonly NodeBase                      Node     = node;
    public readonly AtkComponentListItemRenderer* Renderer = renderer;
}
