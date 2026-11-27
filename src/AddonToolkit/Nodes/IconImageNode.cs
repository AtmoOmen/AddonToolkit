using System.Numerics;

namespace AddonToolkit.Nodes;

/// <summary>
///     用于按图标 ID 显示游戏图标的图像节点。
/// </summary>
public unsafe class IconImageNode : ImageNode
{
    public IconImageNode() =>
        TextureSize = new Vector2(32.0f, 32.0f);

    public uint IconId
    {
        get;
        set
        {
            if (value == field)
                return;

            field = value;
            LoadIcon(value);
        }
    }

    public uint? LoadedIconId => Node->GetIconID();
}
