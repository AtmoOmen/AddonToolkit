using System.Numerics;
using AddonToolkit.BaseTypes;
using AddonToolkit.Nodes;
using AddonToolkit.Styles.Specs;
using AddonToolkit.Timelines;

namespace AddonToolkit.Styles.Island;

/// <summary>无人岛木纹窗口外观（四贴图木纹九宫格、椰树水印、两侧绳结边饰及状态时间轴）。</summary>
public sealed class IslandWindowChrome : WindowChrome
{
    private NineGridNode? background;
    private ImageNode?    watermark;
    private ImageNode?    topDecoration;
    private ImageNode?    bottomDecoration;

    /// <summary>控制椰树水印是否显示。</summary>
    public bool ShowWatermark
    {
        get => watermark?.IsVisible ?? false;
        set => watermark?.IsVisible = value;
    }

    /// <summary>控制两侧绳结边饰是否显示。</summary>
    public bool ShowDecorations
    {
        get => topDecoration?.IsVisible ?? false;
        set
        {
            topDecoration?.IsVisible    = value;
            bottomDecoration?.IsVisible = value;
        }
    }

    public override void AttachUnderlay(NodeBase window)
    {
        background = new NineGridNode();
        BACKGROUND_SPEC.ApplyTo(background);
        background.AddTimeline(CreateStateTimeline());
        background.AttachNode(window);

        watermark = new ImageNode
        {
            TexturePath        = WINDOW_TEXTURE,
            TextureCoordinates = new Vector2(0.0f,   168.0f),
            TextureSize        = new Vector2(248.0f, 208.0f),
            Size               = new Vector2(248.0f, 208.0f)
        };
        watermark.AddTimeline(CreateStateTimeline());
        watermark.AttachNode(window);

        topDecoration = new ImageNode
        {
            TexturePath        = WINDOW_TEXTURE,
            TextureCoordinates = new Vector2(0.0f,   106.0f),
            TextureSize        = new Vector2(220.0f, 62.0f),
            Size               = new Vector2(220.0f, 62.0f),
            Position           = new Vector2(8.0f,   0.0f),
            Origin             = new Vector2(0.0f,   31.0f),
            RotationDegrees    = 90.0f
        };
        topDecoration.AddTimeline(CreateStateTimeline());
        topDecoration.AttachNode(window);

        bottomDecoration = new ImageNode
        {
            TexturePath        = WINDOW_TEXTURE,
            TextureCoordinates = new Vector2(0.0f,   106.0f),
            TextureSize        = new Vector2(220.0f, 62.0f),
            Size               = new Vector2(220.0f, 62.0f),
            Origin             = new Vector2(0.0f,   31.0f),
            RotationDegrees    = 90.0f
        };
        bottomDecoration.AddTimeline(CreateStateTimeline());
        bottomDecoration.AttachNode(window);
    }

    public override void UpdateLayout(Vector2 windowSize, bool showHeader)
    {
        if (background is null ||
            watermark is null  ||
            bottomDecoration is null)
            return;

        var backgroundHeight = MathF.Max(windowSize.Y, MIN_NINE_GRID_HEIGHT);
        background.Size           = windowSize with { Y = backgroundHeight };
        background.ScaleY         = windowSize.Y / backgroundHeight;
        watermark.Position        = new Vector2(windowSize.X - 262.0f, 16.0f);
        bottomDecoration.Position = new Vector2(windowSize.X - 9.0f,   windowSize.Y - 247.0f);
    }

    private static Timeline CreateStateTimeline() =>
        new TimelineBuilder()
            .AddFrameSetWithFrame(1,  9,  1,  multiplyColor: new Vector3(100.0f))
            .AddFrameSetWithFrame(10, 19, 10, multiplyColor: new Vector3(100.0f))
            .AddFrameSetWithFrame(20, 29, 20, multiplyColor: new Vector3(60.0f))
            .Build();

    #region 常量

    private const float  MIN_NINE_GRID_HEIGHT = 256.0f;
    private const string WINDOW_TEXTURE       = "ui/uld/Mji_Window.tex";

    private static readonly NineGridSpec BACKGROUND_SPEC = NineGridSpec.MultiPart
    (
        [
            new("ui/uld/MJI_Bg.tex", Vector2.Zero, new Vector2(128.0f,  128.0f)),
            new("ui/uld/MJI_BgV.tex", Vector2.Zero, new Vector2(64.0f,  128.0f)),
            new("ui/uld/MJI_Bg.tex", new Vector2(128.0f,                0.0f), new Vector2(128.0f, 128.0f)),
            new("ui/uld/MJI_BgH.tex", Vector2.Zero, new Vector2(128.0f, 64.0f)),
            new("ui/uld/MJI_BgHV.tex", Vector2.Zero, new Vector2(64.0f, 64.0f)),
            new("ui/uld/MJI_BgH.tex", new Vector2(128.0f,               0.0f), new Vector2(128.0f,   64.0f)),
            new("ui/uld/MJI_Bg.tex", new Vector2(0.0f,                  128.0f), new Vector2(128.0f, 128.0f)),
            new("ui/uld/MJI_BgV.tex", new Vector2(0.0f,                 128.0f), new Vector2(64.0f,  128.0f)),
            new("ui/uld/MJI_Bg.tex", new Vector2(128.0f,                128.0f), new Vector2(128.0f, 128.0f))
        ],
        new Vector4(32.0f)
    );

    #endregion
}
