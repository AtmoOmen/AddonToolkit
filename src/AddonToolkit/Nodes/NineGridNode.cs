using System.Numerics;
using AddonToolkit.BaseTypes;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Nodes;

/// <summary>
///     游戏原生九宫格节点实现。
/// </summary>
public unsafe class NineGridNode : PartsNodeBase<AtkNineGridNode>
{
    public NineGridNode() : base(NodeType.NineGrid) =>
        Node->PartsList = PartsList.InternalPartsList;

    public uint PartId
    {
        get => Node->PartId;
        set => Node->PartId = value;
    }

    public Vector4 Offsets
    {
        get => new(Node->TopOffset, Node->BottomOffset, Node->LeftOffset, Node->RightOffset);
        set
        {
            Node->TopOffset    = (short)value.X;
            Node->BottomOffset = (short)value.Y;
            Node->LeftOffset   = (short)value.Z;
            Node->RightOffset  = (short)value.W;
        }
    }

    public float TopOffset
    {
        get => Node->TopOffset;
        set => Node->TopOffset = (short)value;
    }

    public float BottomOffset
    {
        get => Node->BottomOffset;
        set => Node->BottomOffset = (short)value;
    }

    public float LeftOffset
    {
        get => Node->LeftOffset;
        set => Node->LeftOffset = (short)value;
    }

    public float RightOffset
    {
        get => Node->RightOffset;
        set => Node->RightOffset = (short)value;
    }

    public uint BlendMode
    {
        get => Node->BlendMode;
        set => Node->BlendMode = value;
    }

    public byte PartsRenderType
    {
        get => Node->PartsTypeRenderType;
        set => Node->PartsTypeRenderType = value;
    }

    protected override int ActivePartIndex => (int)PartId;

    protected override void ClearNativePartsList() =>
        Node->PartsList = null;
}
