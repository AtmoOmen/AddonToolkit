using System.Diagnostics.CodeAnalysis;
using FFXIVClientStructs.FFXIV.Client.Graphics.Kernel;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Nodes;

/// <summary>
///     引用外部持有的内核纹理指针的图像节点。
/// </summary>
[Experimental("AddonToolkitExperimental_TextureImageNode")]
public unsafe class TextureImageNode : ImageNode
{
    public void SetTexture
    (
        Texture* texture
    )
    {
        var part = EnsureCurrentPart();
        if (part is null ||
            part->UldAsset is null)
            return;

        part->UldAsset->AtkTexture.KernelTexture = texture;
        part->UldAsset->AtkTexture.TextureType   = TextureType.KernelTexture;
    }

    protected override void Dispose
    (
        bool disposing,
        bool isNativeDestructor
    )
    {
        if (!disposing)
            return;

        var part = CurrentPart;

        if (part is not null &&
            part->UldAsset is not null)
        {
            part->UldAsset->AtkTexture.KernelTexture = null;
            part->UldAsset->AtkTexture.TextureType   = 0;
        }

        base.Dispose(disposing, isNativeDestructor);
    }
}
