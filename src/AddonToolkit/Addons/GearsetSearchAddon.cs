using AddonToolkit.Nodes;
using FFXIVClientStructs.FFXIV.Client.UI.Misc;
using FFXIVClientStructs.FFXIV.Component.GUI;
using OmenTools.Utils.FuzzyMatcher;

namespace AddonToolkit.Addons;

/// <summary>
///     在打开时读取现有装备套装，并按名称搜索和选择套装。
/// </summary>
public class GearsetSearchAddon : AbstractSearchAddon<RaptureGearsetModule.GearsetEntry, GearsetListItemNode>
{
    /// <inheritdoc />
    protected override unsafe void OnSetup(AtkUnitBase* addon, Span<AtkValue> atkValueSpan)
    {
        var module  = RaptureGearsetModule.Instance();
        var options = new List<RaptureGearsetModule.GearsetEntry>();

        foreach (var entry in module->Entries)
        {
            if ((entry.Flags & RaptureGearsetModule.GearsetFlag.Exists) != 0)
                options.Add(entry);
        }

        options.Sort(static (left, right) => left.Id.CompareTo(right.Id));
        OptionsList = options;
        base.OnSetup(addon, atkValueSpan);
    }

    /// <inheritdoc />
    protected override IEnumerable<FuzzySearchField> GetSearchFields(RaptureGearsetModule.GearsetEntry option)
    {
        yield return new FuzzySearchField(option.NameString, NAME_WEIGHT, NAME_PINYIN_WEIGHT);
    }
}
