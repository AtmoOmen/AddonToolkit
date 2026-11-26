using AddonToolkit.Nodes;
using Lumina.Excel.Sheets;
using OmenTools.Utils.FuzzyMatcher;

namespace AddonToolkit.Addons;

/// <summary>
///     按物品名称和物品分类搜索并选择物品。
/// </summary>
public class ItemSearchAddon : AbstractSearchAddon<Item, ItemListItemNode>
{
    /// <inheritdoc />
    protected override IEnumerable<FuzzySearchField> GetSearchFields(Item option)
    {
        yield return new FuzzySearchField(option.Name.ToString(), NAME_WEIGHT, NAME_PINYIN_WEIGHT);
        yield return new FuzzySearchField
        (
            option.ItemUICategory.ValueNullable?.Name.ToString() ?? string.Empty,
            DETAIL_WEIGHT,
            DETAIL_PINYIN_WEIGHT
        );
    }
}
