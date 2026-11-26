using AddonToolkit.Nodes;
using Lumina.Excel.Sheets;
using OmenTools.Utils.FuzzyMatcher;

namespace AddonToolkit.Addons;

/// <summary>
///     按职业名称或缩写搜索并选择职业。
/// </summary>
public class ClassJobSearchAddon : AbstractSearchAddon<ClassJob, ClassJobListItemNode>
{
    /// <inheritdoc />
    protected override IEnumerable<FuzzySearchField> GetSearchFields(ClassJob option)
    {
        yield return new FuzzySearchField(option.Name.ToString(),         NAME_WEIGHT,   NAME_PINYIN_WEIGHT);
        yield return new FuzzySearchField(option.Abbreviation.ToString(), DETAIL_WEIGHT, 0);
    }
}
