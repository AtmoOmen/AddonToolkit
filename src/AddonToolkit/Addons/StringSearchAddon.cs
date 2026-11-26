using AddonToolkit.Nodes;
using OmenTools.Utils.FuzzyMatcher;

namespace AddonToolkit.Addons;

/// <summary>
///     提供字符串的模糊搜索、单选和多选窗口。
/// </summary>
public class StringSearchAddon : AbstractSearchAddon<string, StringListItemNode>
{
    /// <inheritdoc />
    protected override IEnumerable<FuzzySearchField> GetSearchFields(string option)
    {
        yield return new FuzzySearchField(option, NAME_WEIGHT, NAME_PINYIN_WEIGHT);
    }
}
