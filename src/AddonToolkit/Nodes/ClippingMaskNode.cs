using AddonToolkit.BaseTypes;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Nodes;

/// <summary>
///     游戏原生裁剪遮罩节点实现。
/// </summary>
public unsafe class ClippingMaskNode : PartsNodeBase<AtkClippingMaskNode>
{
    public ClippingMaskNode() : base(NodeType.ClippingMask) =>
        Node->PartsList = PartsList.InternalPartsList;

    public ushort PartId
    {
        get => Node->PartId;
        set => Node->PartId = value;
    }

    protected override int ActivePartIndex => PartId;

    protected override void ClearNativePartsList() =>
        Node->PartsList = null;
}
