using AddonToolkit.Nodes;
using Lumina.Excel.Sheets;
using OmenTools.Utils.FuzzyMatcher;

namespace AddonToolkit.Addons;

/// <summary>
///     按区域名称或副本名称搜索并选择区域。
/// </summary>
public class TerritoryTypeSearchAddon : AbstractSearchAddon<TerritoryType, TerritoryTypeListItemNode>
{
    /// <inheritdoc />
    protected override IEnumerable<FuzzySearchField> GetSearchFields(TerritoryType option)
    {
        yield return new FuzzySearchField
        (
            option.PlaceName.ValueNullable?.Name.ToString() ?? string.Empty,
            NAME_WEIGHT,
            NAME_PINYIN_WEIGHT
        );
        yield return new FuzzySearchField
        (
            option.ContentFinderCondition.ValueNullable?.Name.ToString() ?? string.Empty,
            DETAIL_WEIGHT,
            DETAIL_PINYIN_WEIGHT
        );
    }
}
