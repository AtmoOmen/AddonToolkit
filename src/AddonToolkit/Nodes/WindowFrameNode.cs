using System.Numerics;
using AddonToolkit.Enums;
using AddonToolkit.Interfaces;
using AddonToolkit.Nodes.Simplified;

namespace AddonToolkit.Nodes;

/// <summary>
///     仅绘制窗口背景、渐变和焦点边框，不包含标题及窗口控制按钮。
/// </summary>
public sealed class WindowFrameNode : ResNode, ILayoutUpdatable
{
    private readonly WindowBackgroundTextureNode backgroundFrame;
    private readonly SimpleImageNode             backgroundGradient;
    private readonly WindowBackgroundTextureNode foregroundFrame;

    /// <summary>
    ///     创建随游戏主题加载的窗口边框。
    /// </summary>
    public WindowFrameNode()
    {
        backgroundFrame = new WindowBackgroundTextureNode(false)
        {
            Offsets         = FRAME_OFFSETS,
            PartsRenderType = FRAME_RENDER_TYPE
        };
        backgroundFrame.AttachNode(this);

        backgroundGradient = new SimpleImageNode
        {
            WrapMode           = WrapMode.Stretch,
            TexturePath        = GRADIENT_TEXTURE,
            TextureCoordinates = GRADIENT_COORDINATES,
            TextureSize        = GRADIENT_SIZE
        };
        backgroundGradient.AttachNode(this);

        foregroundFrame = new WindowBackgroundTextureNode(true)
        {
            Offsets         = FRAME_OFFSETS,
            PartsRenderType = FRAME_RENDER_TYPE
        };
        foregroundFrame.AttachNode(this);
    }

    /// <summary>
    ///     获取或设置是否显示焦点边框，并在状态改变时发送对应回调。
    /// </summary>
    public bool IsFocused
    {
        get => foregroundFrame.IsVisible;
        set
        {
            if (IsFocused == value)
                return;

            foregroundFrame.IsVisible = value;

            if (value)
                OnFocused?.Invoke();
            else
                OnUnfocused?.Invoke();
        }
    }

    /// <summary>
    ///     获取或设置边框获得焦点时执行的回调。
    /// </summary>
    public Action? OnFocused { get; set; }

    /// <summary>
    ///     获取或设置边框失去焦点时执行的回调。
    /// </summary>
    public Action? OnUnfocused { get; set; }

    /// <inheritdoc />
    public void RecalculateLayout()
    {
        backgroundFrame.Size        = Size;
        foregroundFrame.Size        = Size;
        backgroundGradient.Position = GRADIENT_POSITION;
        backgroundGradient.Size     = Vector2.Max(Vector2.Zero, Size - GRADIENT_INSET);
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();
        RecalculateLayout();
    }

    #region 常量

    private const byte   FRAME_RENDER_TYPE = 19;
    private const string GRADIENT_TEXTURE  = "ui/uld/WindowA_Gradation.tex";

    private static readonly Vector4 FRAME_OFFSETS        = new(64, 32, 32, 32);
    private static readonly Vector2 GRADIENT_COORDINATES = new(6, 2);
    private static readonly Vector2 GRADIENT_SIZE        = new(24, 24);
    private static readonly Vector2 GRADIENT_POSITION    = new(4, 4);
    private static readonly Vector2 GRADIENT_INSET       = new(8, 16);

    #endregion
}
