using FFXIVClientStructs.FFXIV.Client.UI.Misc;
using Dalamud.Game.Text;

namespace AddonToolkit.Nodes;

/// <summary>
///     在虚拟列表中显示装备套装的职业图标、名称、平均品级和编号。
/// </summary>
public class GearsetListItemNode : IconListItemNode<RaptureGearsetModule.GearsetEntry>
{
    /// <inheritdoc />
    protected override void SetNodeData(RaptureGearsetModule.GearsetEntry itemData)
    {
        IconNode.IconId         = itemData.ClassJob + CLASS_JOB_ICON_OFFSET;
        LabelTextNode.String    = itemData.NameString;
        SubLabelTextNode.String = $"{SeIconChar.ItemLevel.ToIconString()}{itemData.ItemLevel}";
        IDTextNode.String       = (itemData.Id + 1).ToString();
    }

    #region 常量

    private const uint CLASS_JOB_ICON_OFFSET = 62000;

    #endregion
}
