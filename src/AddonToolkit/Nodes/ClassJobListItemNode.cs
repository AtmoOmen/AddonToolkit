using Lumina.Excel.Sheets;

namespace AddonToolkit.Nodes;

/// <summary>
///     在虚拟列表中显示职业图标、名称、缩写和编号。
/// </summary>
public class ClassJobListItemNode : IconListItemNode<ClassJob>
{
    /// <inheritdoc />
    protected override void SetNodeData(ClassJob itemData)
    {
        IconNode.IconId         = itemData.RowId + CLASS_JOB_ICON_OFFSET;
        LabelTextNode.String    = itemData.Name;
        SubLabelTextNode.String = itemData.Abbreviation;
        IDTextNode.String       = itemData.RowId.ToString();
    }

    #region 常量

    private const uint CLASS_JOB_ICON_OFFSET = 62000;

    #endregion
}
