using System.Numerics;
using AddonToolkit.Enums;
using AddonToolkit.Nodes.Simplified;
using Lumina.Excel.Sheets;
using OmenTools.Extensions;
using OmenTools.Interop.Game.Lumina;

namespace AddonToolkit.Nodes;

/// <summary>
///     使用游戏原生 <c>ui/uld/ListColorChooser.tex</c> 纹理绘制的染剂色块节点，
///     支持方形与圆形样式、金属斜向高光、选中发光边框以及彩虹色轮显示。
/// </summary>
public sealed class DyeSwatchNode : ResNode
{
    private readonly SimpleImageNode fillNode;
    private readonly SimpleImageNode metallicNode;
    private readonly SimpleImageNode frameNode;
    private readonly SimpleImageNode selectedNode;
    private readonly bool            isCircle;

    /// <summary>
    ///     构造一个新的 <see cref="DyeSwatchNode" /> 实例。
    /// </summary>
    /// <param name="isCircle">为 <see langword="true" /> 时使用圆形色块样式，否则使用方形色块样式。</param>
    public DyeSwatchNode
    (
        bool isCircle = false
    )
    {
        this.isCircle = isCircle;

        var fillCoordinates = isCircle ?
                                  new Vector2(0f, 0f) :
                                  new Vector2(0f, 48f);
        var partSize = isCircle ?
                           new Vector2(48f, 48f) :
                           new Vector2(40f, 40f);
        var frameCoordinates = isCircle ?
                                   new Vector2(48f, 0f) :
                                   new Vector2(40f, 48f);
        var selectedCoordinates = isCircle ?
                                      new Vector2(96f, 0f) :
                                      new Vector2(80f, 48f);

        fillNode = new()
        {
            TexturePath        = TEXTURE_PATH,
            TextureCoordinates = fillCoordinates,
            TextureSize        = partSize,
            WrapMode           = WrapMode.Stretch
        };
        fillNode.AttachNode(this);

        metallicNode = new()
        {
            TexturePath        = TEXTURE_PATH,
            TextureCoordinates = new(48f, 88f),
            TextureSize        = new(40f, 40f),
            WrapMode           = WrapMode.Stretch,
            Alpha              = METALLIC_ALPHA,
            IsVisible          = false
        };
        metallicNode.AttachNode(this);

        frameNode = new()
        {
            TexturePath        = TEXTURE_PATH,
            TextureCoordinates = frameCoordinates,
            TextureSize        = partSize,
            WrapMode           = WrapMode.Stretch
        };
        frameNode.AttachNode(this);

        selectedNode = new()
        {
            TexturePath        = TEXTURE_PATH,
            TextureCoordinates = selectedCoordinates,
            TextureSize        = partSize,
            WrapMode           = WrapMode.Stretch,
            IsVisible          = false
        };
        selectedNode.AttachNode(this);
    }

    /// <summary>
    ///     获取或设置色块的主填充颜色（RGBA，分量范围 0 至 1）。
    /// </summary>
    public Vector4 SwatchColor
    {
        get => fillNode.Color;
        set => fillNode.Color = value;
    }

    /// <summary>
    ///     获取或设置是否叠加游戏原生的金属光泽斜向高光层。
    /// </summary>
    public bool IsMetallic
    {
        get => metallicNode.IsVisible;
        set => metallicNode.IsVisible = value;
    }

    /// <summary>
    ///     获取或设置是否显示选中态发光边框。
    /// </summary>
    public bool IsSelected
    {
        get => selectedNode.IsVisible;
        set => selectedNode.IsVisible = value;
    }

    /// <summary>
    ///     获取或设置是否将填充层切换为游戏原生的彩虹色轮纹理（常用于稀有色系图标）。
    /// </summary>
    public bool IsRainbow
    {
        get;
        set
        {
            field = value;

            if (value)
            {
                fillNode.TextureCoordinates = new(0f, 88f);
                fillNode.TextureSize        = new(48f, 48f);
                fillNode.Color              = Vector4.One;
            }
            else
            {
                fillNode.TextureCoordinates = isCircle ?
                                                  new Vector2(0f, 0f) :
                                                  new Vector2(0f, 48f);
                fillNode.TextureSize = isCircle ?
                                           new Vector2(48f, 48f) :
                                           new Vector2(40f, 40f);
            }
        }
    }

    /// <summary>
    ///     根据指定的 <see cref="Stain" /> 数据行同步色块颜色与金属高光状态。
    /// </summary>
    /// <param name="stain">染剂数据行。</param>
    public void SetStain
    (
        Stain stain
    )
    {
        IsRainbow   = false;
        SwatchColor = stain.Color.ReverseToVector4();
        IsMetallic  = stain.IsMetallic;
    }

    /// <summary>
    ///     根据染剂行号查询 <see cref="Stain" /> 数据表并同步色块颜色与金属高光状态。
    /// </summary>
    /// <param name="stainID">染剂在 <see cref="Stain" /> 表中的行号。</param>
    /// <returns>成功找到对应染剂并更新时返回 <see langword="true" />，否则返回 <see langword="false" />。</returns>
    public bool SetStain
    (
        uint stainID
    )
    {
        if (!LuminaGetter.TryGetRow<Stain>(stainID, out var stain))
            return false;

        SetStain(stain);
        return true;
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();

        fillNode.Size     = Size;
        metallicNode.Size = Size;
        frameNode.Size    = Size;
        selectedNode.Size = Size;
    }

    #region 常量

    private const string TEXTURE_PATH   = "ui/uld/ListColorChooser.tex";
    private const float  METALLIC_ALPHA = 0.72f;

    #endregion
}
