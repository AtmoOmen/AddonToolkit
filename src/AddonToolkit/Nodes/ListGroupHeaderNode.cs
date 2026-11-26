using FFXIVClientStructs.FFXIV.Component.GUI;
using AddonToolkit.Nodes.Simplified;
using Lumina.Text.ReadOnly;

namespace AddonToolkit.Nodes;

/// <summary>
///     使用游戏原生菱形分隔条纹理的列表分组标题，按节点宽度自动调整背景和文本区域。
/// </summary>
public sealed class ListGroupHeaderNode : HorizontalListNode
{
    private readonly SimpleNineGridNode background;

    /// <summary>
    ///     创建与家具管理界面分组标题一致的节点，默认高度为24像素。
    /// </summary>
    public ListGroupHeaderNode()
    {
        background = new()
        {
            TexturePath        = TEXTURE_PATH,
            TextureCoordinates = new(0f, 0f),
            TextureSize        = new(424f, HEADER_HEIGHT),
            LeftOffset         = 25,
            RightOffset        = 20
        };
        background.AttachNode(this);

        Label = new()
        {
            Height             = 21f,
            Y                  = 1f,
            FontSize           = 12,
            LineSpacing        = 0,
            AlignmentType      = AlignmentType.Left,
            UseThemeEmboss     = false,
            TextFlags          = 0,
            TextColorID        = HEADER_COLOR,
            TextOutlineColorID = HEADER_COLOR
        };
        AddNode(Label);

        FirstItemSpacing = 22f;
        Size             = new(288f, HEADER_HEIGHT);
    }

    /// <summary>
    ///     获取标题文本节点，可用于调整字体、颜色、描边和文本提示。
    /// </summary>
    public TextNode Label { get; }

    /// <summary>
    ///     获取或设置标题的原生富文本；设置后同步重新计算文本布局。
    /// </summary>
    public ReadOnlySeString String
    {
        get => Label.String;
        set
        {
            Label.String = value;
            RecalculateLayout();
        }
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();

        background.Size = Size;
        Label.Width     = Math.Max(0f, Width - 34f);
    }

    #region 常量

    private const string TEXTURE_PATH  = "ui/uld/Journal_Separator.tex";
    private const float  HEADER_HEIGHT = 24f;
    private const uint   HEADER_COLOR  = 7;

    #endregion
}
