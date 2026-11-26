using System.Numerics;

namespace AddonToolkit.Nodes;

/// <summary>
///     带游戏原生立体边框的左右双色拼合对比色块节点，适用于相近色、染色前后或双色搭配的直观对比展示。
/// </summary>
public sealed class SplitColorSwatchNode : ResNode
{
    private readonly ColorImageNode leftColorNode;
    private readonly ColorImageNode rightColorNode;
    private readonly NineGridNode   frameNode;

    /// <summary>
    ///     构造一个新的 <see cref="SplitColorSwatchNode" /> 实例。
    /// </summary>
    public SplitColorSwatchNode()
    {
        leftColorNode = new();
        leftColorNode.AttachNode(this);

        rightColorNode = new();
        rightColorNode.AttachNode(this);

        frameNode = new()
        {
            Offsets = new(FRAME_OFFSET)
        };
        frameNode.AddPart(TEXTURE_PATH, new(45f, 53f), new(30f, 30f));
        frameNode.AttachNode(this);
    }

    /// <summary>
    ///     获取或设置左半区显示的颜色（RGBA，分量范围 0 至 1）。
    /// </summary>
    public Vector4 LeftColor
    {
        get => leftColorNode.Color;
        set => leftColorNode.Color = value;
    }

    /// <summary>
    ///     获取或设置右半区显示的颜色（RGBA，分量范围 0 至 1）。
    /// </summary>
    public Vector4 RightColor
    {
        get => rightColorNode.Color;
        set => rightColorNode.Color = value;
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();

        var innerWidth  = MathF.Max(2f, Width  - (BORDER_INSET * 2f));
        var innerHeight = MathF.Max(2f, Height - (BORDER_INSET * 2f));
        var halfWidth   = innerWidth * 0.5f;

        leftColorNode.Position  = new(BORDER_INSET, BORDER_INSET);
        leftColorNode.Size      = new(halfWidth, innerHeight);
        rightColorNode.Position = new(BORDER_INSET + halfWidth, BORDER_INSET);
        rightColorNode.Size     = new(innerWidth   - halfWidth, innerHeight);
        frameNode.Size          = Size;
        frameNode.Offsets       = new(MathF.Min(FRAME_OFFSET, MathF.Floor(MathF.Min(Width, Height) * 0.5f)));
    }

    #region 常量

    private const string TEXTURE_PATH = "ui/uld/ListColorChooser.tex";
    private const float  BORDER_INSET = 1f;
    private const float  FRAME_OFFSET = 6f;

    #endregion
}
