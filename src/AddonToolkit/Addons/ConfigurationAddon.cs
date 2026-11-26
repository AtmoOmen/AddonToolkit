using AddonToolkit.BaseTypes;
using AddonToolkit.Enums;
using AddonToolkit.Interfaces;
using AddonToolkit.Nodes;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Data.Parsing.Uld;
using Lumina.Text.ReadOnly;
using OmenTools.Utils.FuzzyMatcher;

namespace AddonToolkit.Addons;

/// <summary>
///     通过可搜索的虚拟列表选择条目，并在相邻区域编辑条目配置。
/// </summary>
/// <typeparam name="T">需要编辑的条目类型。</typeparam>
/// <typeparam name="TListNode">显示条目的虚拟列表项节点类型。</typeparam>
/// <typeparam name="TConfigurationNode">编辑所选条目的配置节点类型。</typeparam>
public class ConfigurationAddon<T, TListNode, TConfigurationNode> : NativeAddon
    where T : class
    where TListNode : ListItemNode<T>, IListItemNode, new()
    where TConfigurationNode : EntryConfigurationNode<T>, new()
{
    private FuzzyMatcher<T>? matcher;
    private NodeBase?        content;

    /// <summary>
    ///     获取当前正在编辑的条目；未选择时为空。
    /// </summary>
    public T? SelectedEntry { get; private set; }

    /// <summary>
    ///     获取或设置全部条目；窗口打开时重新建立搜索索引并清空旧选择。
    /// </summary>
    public List<T> OptionsList
    {
        get;
        set
        {
            field = value;
            RefreshOptions();
        }
    } = [];

    /// <summary>
    ///     获取或初始化用于建立条目搜索索引的字段选择器，首个字段同时参与标题排序。
    /// </summary>
    public required Func<T, IEnumerable<FuzzySearchField>> GetSearchFields { get; init; }

    /// <summary>
    ///     获取或设置条目配置发生变化时执行的保存回调。
    /// </summary>
    public Action? SaveConfig { get; set; }

    /// <summary>
    ///     获取或设置添加按钮的回调；回调结束后自动刷新条目和搜索索引。
    /// </summary>
    public Action? AddClicked { get; set; }

    /// <summary>
    ///     获取或设置删除条目前执行的回调，参数为即将移除的条目。
    /// </summary>
    public Action<T>? RemoveClicked { get; set; }

    /// <summary>
    ///     获取条目列表与编辑器共用的分栏布局。
    /// </summary>
    protected RatioSplitNode? OptionsConfigurationPage { get; private set; }

    /// <summary>
    ///     获取搜索输入框。
    /// </summary>
    protected SearchInputNode? SearchInputNode { get; private set; }

    /// <summary>
    ///     获取显示搜索结果的虚拟列表。
    /// </summary>
    protected ListNode<T, TListNode>? OptionsListNode { get; private set; }

    /// <summary>
    ///     获取移除当前条目的按钮。
    /// </summary>
    protected TextButtonNode? RemoveButtonNode { get; private set; }

    /// <summary>
    ///     获取编辑当前条目的配置节点。
    /// </summary>
    protected TConfigurationNode? EntryConfigurationNode { get; private set; }

    /// <summary>
    ///     在条目或搜索字段原地变化后重新建立索引，应用当前搜索条件并清空选择。
    /// </summary>
    public void RefreshOptions()
    {
        matcher?.Dispose();
        matcher = null;

        if (OptionsListNode is null)
            return;

        matcher = new FuzzyMatcher<T>(OptionsList, GetSearchFields);
        OnSearchInputReceived(SearchInputNode?.String ?? default);
    }

    /// <summary>
    ///     执行添加回调并刷新条目及其搜索索引。
    /// </summary>
    protected virtual void OnAddClicked()
    {
        AddClicked?.Invoke();
        RefreshOptions();
    }

    /// <summary>
    ///     通知调用方并移除所选条目，随后刷新结果并清空编辑状态。
    /// </summary>
    protected virtual void OnRemoveClicked()
    {
        if (SelectedEntry is not { } entry)
            return;

        RemoveClicked?.Invoke(entry);
        OptionsList.Remove(entry);
        RefreshOptions();
    }

    /// <summary>
    ///     同步所选条目、配置内容与删除按钮状态。
    /// </summary>
    /// <param name="entry">当前所选条目，或表示取消选择的空值。</param>
    protected virtual void OnEntrySelected(T? entry)
    {
        SelectedEntry = entry;
        EntryConfigurationNode?.SelectEntry(entry);
        RemoveButtonNode?.IsEnabled = entry is not null;
    }

    /// <summary>
    ///     使用当前搜索索引更新结果并取消旧选择。
    /// </summary>
    /// <param name="searchString">当前输入的搜索文本。</param>
    protected virtual void OnSearchInputReceived(ReadOnlySeString searchString)
    {
        if (OptionsListNode is null)
            return;

        OptionsListNode.ClearSelection();
        OnEntrySelected(null);
        var query = searchString.ToString();
        OptionsListNode.OptionsList = string.IsNullOrWhiteSpace(query) ?
                                          OptionsList :
                                          [.. matcher.Search(query)];
    }

    /// <summary>
    ///     为已创建的条目配置页构造窗口内容容器。
    /// </summary>
    /// <param name="optionsPage">已包含搜索、列表和条目编辑器的配置页。</param>
    /// <returns>需要挂载到窗口并随窗口缩放的内容节点。</returns>
    protected virtual NodeBase CreateContent(RatioSplitNode optionsPage) => optionsPage;

    /// <inheritdoc />
    protected override unsafe void OnSetup(AtkUnitBase* addon, Span<AtkValue> atkValueSpan)
    {
        base.OnSetup(addon, atkValueSpan);
        SearchInputNode = new SearchInputNode
        {
            Height          = CONTROL_HEIGHT,
            OnInputReceived = OnSearchInputReceived,
            NavIndex        = SEARCH_NAV_INDEX,
            NavDown         = RESULTS_NAV_INDEX,
            NavUp           = ADD_NAV_INDEX,
            NavRight        = BODY_NAV_INDEX
        };
        OptionsListNode = new ListNode<T, TListNode>
        {
            OptionsList            = [],
            OnItemSelected         = OnEntrySelected,
            AllowMultipleSelection = false,
            ItemSpacing            = RESULT_SPACING,
            NavIndex               = RESULTS_NAV_INDEX,
            NavUp                  = SEARCH_NAV_INDEX,
            NavDown                = ADD_NAV_INDEX,
            NavRight               = BODY_NAV_INDEX
        };
        RemoveButtonNode = new TextButtonNode
        {
            TextId    = REMOVE_TEXT_ID,
            SheetType = NodeData.SheetType.Addon,
            OnClick   = OnRemoveClicked,
            IsEnabled = false
        };
        var selectionLayout = new VerticalListNode
        {
            FitWidth    = true,
            ItemSpacing = CONTENT_SPACING,
            InitialNodes =
            [
                SearchInputNode,
                OptionsListNode,
                new HorizontalFlexNode
                {
                    Height         = CONTROL_HEIGHT,
                    AlignmentFlags = FlexFlags.FitHeight | FlexFlags.FitWidth,
                    ItemSpacing    = CONTENT_SPACING,
                    NavIndex       = ADD_NAV_INDEX,
                    NavUp          = RESULTS_NAV_INDEX,
                    NavDown        = SEARCH_NAV_INDEX,
                    InitialNodes =
                    [
                        new TextButtonNode
                        {
                            TextId    = ADD_TEXT_ID,
                            SheetType = NodeData.SheetType.Addon,
                            OnClick   = OnAddClicked
                        },
                        RemoveButtonNode
                    ]
                }
            ]
        };
        selectionLayout.OnSizeUpdated += () =>
        {
            OptionsListNode.Height = Math.Max(0, selectionLayout.Height - ((CONTROL_HEIGHT + CONTENT_SPACING) * 2));
            selectionLayout.RecalculateLayout();
        };
        EntryConfigurationNode = new TConfigurationNode
        {
            SaveConfig = () => SaveConfig?.Invoke()
        };
        OptionsConfigurationPage = new RatioSplitNode
        {
            Ratios       = [2, 3],
            ItemSpacing  = CONTENT_SPACING,
            InitialNodes = [selectionLayout, EntryConfigurationNode]
        };
        content = CreateContent(OptionsConfigurationPage);
        content.AttachNode(this);
        WindowNode?.OnSizeUpdated += UpdateLayout;
        UpdateLayout();
        RefreshOptions();
    }

    /// <inheritdoc />
    protected override unsafe void OnFinalize(AtkUnitBase* addon)
    {
        WindowNode?.OnSizeUpdated -= UpdateLayout;
        matcher?.Dispose();
        matcher                  = null;
        content                  = null;
        SelectedEntry            = null;
        SearchInputNode          = null;
        OptionsListNode          = null;
        RemoveButtonNode         = null;
        EntryConfigurationNode   = null;
        OptionsConfigurationPage = null;
        base.OnFinalize(addon);
    }

    private void UpdateLayout()
    {
        if (content is null)
            return;

        content.Position = ContentStartPosition;
        content.Size     = ContentSize;
    }

    #region 常量

    private const float CONTROL_HEIGHT    = 28;
    private const float CONTENT_SPACING   = 8;
    private const float RESULT_SPACING    = 2;
    private const uint  ADD_TEXT_ID       = 302;
    private const uint  REMOVE_TEXT_ID    = 85;
    private const int   SEARCH_NAV_INDEX  = 1;
    private const int   RESULTS_NAV_INDEX = 2;
    private const int   ADD_NAV_INDEX     = 100;
    private const int   BODY_NAV_INDEX    = 150;

    #endregion
}
