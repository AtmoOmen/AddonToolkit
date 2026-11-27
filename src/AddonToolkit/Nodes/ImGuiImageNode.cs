using Dalamud.Interface.Textures.TextureWraps;
using Dalamud.Plugin.Services;

namespace AddonToolkit.Nodes;

/// <summary>
///     支持从文件系统或 Dalamud 纹理包装加载纹理的图像节点。
/// </summary>
public class ImGuiImageNode : ImageNode
{
    public override string TexturePath
    {
        get => base.TexturePath;
        set
        {
            if (Path.IsPathRooted(value))
            {
                Alpha = 0.0f;

                Task.Run
                (async () =>
                    {
                        var newTexture = await ITextureProvider.Instance().GetFromFile(value).RentAsync();
                        DLog.Verbose($"从文件系统加载了纹理“{value}”。");

                        await IFramework.Instance().Run
                        (() =>
                            {
                                unsafe
                                {
                                    if (Node is null)
                                        return;

                                    LoadTexture(newTexture);
                                    TextureSize = newTexture.Size;
                                    Alpha       = 1.0f;
                                    MarkDirty();
                                }
                            }
                        );
                    }
                );
            }
            else if (IDataManager.Instance().FileExists(value))
                base.LoadTexture(value);
        }
    }

    private IDalamudTextureWrap? LoadedTexture { get; set; }

    public unsafe void LoadTexture
    (
        IDalamudTextureWrap texture
    )
    {
        var part = EnsureCurrentPart();
        if (part is not null)
            part->LoadTexture(texture);

        if (LoadedTexture is not null)
            DLog.Verbose($"释放纹理“{LoadedTexture}”，准备加载“{texture}”。");

        LoadedTexture?.Dispose();
        LoadedTexture = texture;
    }

    protected override void Dispose
    (
        bool disposing,
        bool isNativeDestructor
    )
    {
        if (!disposing)
            return;

        base.Dispose(disposing, isNativeDestructor);

        if (LoadedTexture is not null)
            DLog.Verbose($"释放纹理“{LoadedTexture}”。");

        LoadedTexture?.Dispose();
        LoadedTexture = null;
    }
}
