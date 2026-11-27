using AddonToolkit.BaseTypes;
using AddonToolkit.Enums;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Nodes;

/// <summary>
///     游戏原生图像节点实现。
/// </summary>
public unsafe class ImageNode : PartsNodeBase<AtkImageNode>
{
    public ImageNode() : base(NodeType.Image) =>
        Node->PartsList = PartsList.InternalPartsList;

    public uint PartId
    {
        get => Node->PartId;
        set => Node->PartId = (ushort)value;
    }

    public WrapMode WrapMode
    {
        get => (WrapMode)Node->WrapMode;
        set => Node->WrapMode = (byte)value;
    }

    public ImageNodeFlags ImageNodeFlags
    {
        get => Node->Flags;
        set => Node->Flags = value;
    }

    public bool FitTexture
    {
        set
        {
            if (!value)
                return;

            ImageNodeFlags = ImageNodeFlags.AutoFit;
            WrapMode       = WrapMode.Stretch;
        }
    }

    protected override int ActivePartIndex => (int)PartId;

    protected override void ClearNativePartsList() =>
        Node->PartsList = null;
}
