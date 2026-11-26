using Lumina.Excel.Sheets;

namespace AddonToolkit.Nodes;

/// <summary>
///     在虚拟列表中显示物品图标、名称、搜索分类及物品编号，并提供物品提示。
/// </summary>
public class ItemListItemNode : IconListItemNode<Item>
{
    /// <inheritdoc />
    protected override void SetNodeData
    (
        Item itemData
    )
    {
        IconNode.IconId         = itemData.Icon;
        LabelTextNode.String    = itemData.Name.ToString();
        SubLabelTextNode.String = itemData.ItemSearchCategory.ValueNullable?.Name.ToString() ?? string.Empty;
        IDTextNode.String       = itemData.RowId.ToString();
        ItemTooltip             = itemData.RowId;
    }
}
