using System.Numerics;
using AddonToolkit.Enums;
using AddonToolkit.Interfaces;
using AddonToolkit.Nodes.Simplified;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Excel.Sheets;

namespace AddonToolkit.Nodes;

/// <summary>
///     在虚拟列表中显示区域加载图、区域名称、副本名称和区域编号。
/// </summary>
public class TerritoryTypeListItemNode : ListItemWithFocusNav<TerritoryType>, IListItemNode
{
    private readonly HorizontalListNode layout;
    private readonly SimpleImageNode    image;
    private readonly TextNode           name;
    private readonly TextNode           description;
    private readonly TextNode           identifier;

    /// <summary>
    ///     获取包含区域加载图的列表项高度。
    /// </summary>
    public static float ItemHeight => ROW_HEIGHT;

    /// <summary>
    ///     创建按加载图和区域信息排列的列表项。
    /// </summary>
    public TerritoryTypeListItemNode()
    {
        image = new SimpleImageNode
        {
            Size       = new Vector2(IMAGE_WIDTH, ROW_HEIGHT),
            FitTexture = true
        };
        name = new TextNode
        {
            Height        = LINE_HEIGHT,
            TextFlags     = TextFlags.Ellipsis,
            AlignmentType = AlignmentType.BottomLeft,
            TextColorID   = 8
        };
        description = new TextNode
        {
            Height        = LINE_HEIGHT,
            TextFlags     = TextFlags.Ellipsis,
            AlignmentType = AlignmentType.TopLeft,
            TextColorID   = 3
        };
        identifier = new TextNode
        {
            TextFlags     = TextFlags.Ellipsis,
            AlignmentType = AlignmentType.Right,
            TextColorID   = 3
        };
        layout = new HorizontalListNode
        {
            FitHeight   = true,
            ItemSpacing = CONTENT_SPACING,
            InitialNodes =
            [
                image,
                new RatioSplitNode
                {
                    LayoutFill     = LayoutFill.Horizontal,
                    Ratios         = CONTENT_RATIOS,
                    ShowSeparators = false,
                    InitialNodes =
                    [
                        new VerticalListNode
                        {
                            FitWidth     = true,
                            InitialNodes = [name, description]
                        },
                        identifier
                    ]
                }
            ]
        };
        layout.AttachNode(this);
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();
        layout.Size = Size;
    }

    /// <inheritdoc />
    protected override void SetNodeData(TerritoryType itemData)
    {
        var fileName = itemData.LoadingImage.ValueNullable?.FileName.ToString();
        image.IsVisible = !string.IsNullOrEmpty(fileName);
        if (image.IsVisible)
            image.LoadTexture($"ui/loadingimage/{fileName}_hr1.tex");

        name.String        = itemData.PlaceName.ValueNullable?.Name.ToString()              ?? string.Empty;
        description.String = itemData.ContentFinderCondition.ValueNullable?.Name.ToString() ?? string.Empty;
        identifier.String  = itemData.RowId.ToString();
        layout.RecalculateLayout();
    }

    #region 常量

    private const float ROW_HEIGHT      = 64;
    private const float LINE_HEIGHT     = 32;
    private const float IMAGE_WIDTH     = 112;
    private const float CONTENT_SPACING = 8;

    private static readonly float[] CONTENT_RATIOS = [9, 1];

    #endregion
}
