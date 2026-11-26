using AddonToolkit.Classes;
using AddonToolkit.Nodes;
using FFXIVClientStructs.FFXIV.Component.GUI;
using OmenTools.Extensions;
using OmenTools.Utils.FuzzyMatcher;

namespace AddonToolkit.Addons;

/// <summary>
///     在打开时采集已加载游戏窗口的显示信息，按内部名称和标题搜索窗口。
/// </summary>
public class WindowSearchAddon : AbstractSearchAddon<WindowListItemData, WindowListItemNode>
{
    /// <inheritdoc />
    protected override unsafe void OnSetup(AtkUnitBase* addon, Span<AtkValue> atkValueSpan)
    {
        var units   = &AtkStage.Instance()->RaptureAtkUnitManager->AllLoadedUnitsList;
        var options = new List<WindowListItemData>(units->Count);

        for (var index = 0; index < units->Count; index++)
        {
            var unit = units->Entries[index].Value;
            if (unit == null || unit == addon)
                continue;

            options.Add(new WindowListItemData(unit->Id, unit->NameString, unit->GetWindowTitle(), unit->IsVisible));
        }

        OptionsList = [.. options.OrderByDescending(static option => option.IsVisible)];
        base.OnSetup(addon, atkValueSpan);
    }

    /// <inheritdoc />
    protected override IEnumerable<FuzzySearchField> GetSearchFields(WindowListItemData option)
    {
        yield return new FuzzySearchField(option.Name,  NAME_WEIGHT,   0);
        yield return new FuzzySearchField(option.Title, DETAIL_WEIGHT, DETAIL_PINYIN_WEIGHT);
    }
}
