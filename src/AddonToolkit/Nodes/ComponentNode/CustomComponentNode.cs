using AddonToolkit.BaseTypes.ComponentNode;
using AddonToolkit.Classes;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Text.ReadOnly;

namespace AddonToolkit.Nodes;

/// <summary>
///     基于游戏原生基础组件构建的自定义复合组件节点。
/// </summary>
public class CustomComponentNode : ComponentNode<AtkComponentBase, AtkUldComponentDataBase>
{
    public CustomComponentNode() =>
        InitializeComponentEvents();

    public override ReadOnlySeString TextTooltip
    {
        get => CollisionNode.TextTooltip;
        set => CollisionNode.TextTooltip = value;
    }

    public override uint ActionTooltip
    {
        get => CollisionNode.ActionTooltip;
        set => CollisionNode.ActionTooltip = value;
    }

    public override uint ItemTooltip
    {
        get => CollisionNode.ItemTooltip;
        set => CollisionNode.ItemTooltip = value;
    }

    public override InventoryItemTooltip? InventoryItemTooltip
    {
        get => CollisionNode.InventoryItemTooltip;
        set => CollisionNode.InventoryItemTooltip = value;
    }
}
