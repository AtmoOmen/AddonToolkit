using AddonToolkit.BaseTypes;
using AddonToolkit.Classes;
using AddonToolkit.Interfaces;
using AddonToolkit.Nodes;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Data.Parsing.Uld;

namespace AddonToolkit.Addons;

/// <summary>
///     在条目配置页之外提供独立的常规配置页，共用搜索、选择及条目管理能力。
/// </summary>
/// <typeparam name="T">需要编辑的条目类型。</typeparam>
/// <typeparam name="TListNode">显示条目的虚拟列表项节点类型。</typeparam>
/// <typeparam name="TConfigurationNode">编辑所选条目的配置节点类型。</typeparam>
/// <typeparam name="TGeneralNode">显示常规配置的节点类型。</typeparam>
public class TabbedConfigurationAddon<T, TListNode, TConfigurationNode, TGeneralNode>
    : ConfigurationAddon<T, TListNode, TConfigurationNode>
    where T : class
    where TListNode : ListItemNode<T>, IListItemNode, new()
    where TConfigurationNode : EntryConfigurationNode<T>, new()
    where TGeneralNode : NodeBase, new()
{
    /// <summary>
    ///     获取常规配置页节点；窗口创建前及释放后为空。
    /// </summary>
    protected TGeneralNode? GeneralConfigurationPage { get; private set; }

    /// <inheritdoc />
    protected override NodeBase CreateContent(RatioSplitNode optionsPage)
    {
        GeneralConfigurationPage = new TGeneralNode();
        var tabs = new TabbedContentNode();
        tabs.AddTab
        (
            new TabBarEntry
            {
                TextId    = OPTIONS_TEXT_ID,
                SheetType = NodeData.SheetType.Addon
            },
            optionsPage
        );
        tabs.AddTab
        (
            new TabBarEntry
            {
                TextId    = GENERAL_TEXT_ID,
                SheetType = NodeData.SheetType.Addon
            },
            GeneralConfigurationPage
        );
        return tabs;
    }

    /// <inheritdoc />
    protected override unsafe void OnFinalize(AtkUnitBase* addon)
    {
        GeneralConfigurationPage = null;
        base.OnFinalize(addon);
    }

    #region 常量

    private const uint OPTIONS_TEXT_ID = 465;
    private const uint GENERAL_TEXT_ID = 662;

    #endregion
}
