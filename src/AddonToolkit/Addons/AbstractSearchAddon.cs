using System.Numerics;
using AddonToolkit.BaseTypes;
using AddonToolkit.Interfaces;
using AddonToolkit.Nodes;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Data.Parsing.Uld;
using Lumina.Text.ReadOnly;
using OmenTools.Utils.FuzzyMatcher;

namespace AddonToolkit.Addons;

/// <summary>
///     使用虚拟列表和预建模糊搜索索引提供单选或多选窗口。
/// </summary>
/// <typeparam name="T">可供选择的数据类型。</typeparam>
/// <typeparam name="TNode">显示每项数据的虚拟列表节点类型。</typeparam>
public abstract class AbstractSearchAddon<T, TNode> : NativeAddon
    where TNode : ListItemNode<T>, IListItemNode, new()
{
    private FuzzyMatcher<T>?  matcher;
    private VerticalListNode? layout;
    private bool              confirmed;

    /// <summary>
    ///     获取或设置全部候选项；窗口已创建时重新建立索引并应用当前搜索条件。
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
    ///     获取最近一次确认的选择；重新打开或取消时清空。
    /// </summary>
    public List<T> SelectedOptions { get; private set; } = [];

    /// <summary>
    ///     获取或初始化是否允许同时选择多项。
    /// </summary>
    public bool AllowMultiselect { get; init; }

    /// <summary>
    ///     获取或设置确认选择后执行的回调，参数为已选数据的独立列表。
    /// </summary>
    public Action<List<T>>? ConfirmedSelections { get; set; }

    protected SearchInputNode?    SearchInputNode { get; private set; }
    protected ListNode<T, TNode>? ResultsListNode { get; private set; }

    /// <summary>
    ///     在候选项或其搜索字段原地修改后，重建索引并清空旧选择。
    /// </summary>
    public void RefreshOptions()
    {
        matcher?.Dispose();
        matcher = null;

        if (ResultsListNode is null)
            return;

        matcher = new FuzzyMatcher<T>(OptionsList, GetSearchFields);
        ResultsListNode.ClearSelection();
        OnSearchInputReceived(SearchInputNode?.String ?? default);
    }

    /// <summary>
    ///     定义候选项的搜索字段，首个字段作为标题参与结果排序。
    /// </summary>
    /// <param name="option">需要建立索引的候选项。</param>
    /// <returns>候选项的名称及其他可搜索字段。</returns>
    protected abstract IEnumerable<FuzzySearchField> GetSearchFields(T option);

    /// <summary>
    ///     根据输入文本更新结果；空输入显示全部候选项。
    /// </summary>
    /// <param name="searchString">当前搜索文本。</param>
    protected virtual void OnSearchInputReceived(ReadOnlySeString searchString)
    {
        if (ResultsListNode is null)
            return;

        var query = searchString.ToString();
        ResultsListNode.OptionsList = string.IsNullOrWhiteSpace(query) ?
                                          OptionsList :
                                          [.. matcher?.Search(query) ?? []];
    }

    /// <summary>
    ///     在搜索框完成输入时提供扩展入口。
    /// </summary>
    /// <param name="searchString">完成输入时的搜索文本。</param>
    protected virtual void OnSearchInputComplete(ReadOnlySeString searchString)
    {
    }

    /// <summary>
    ///     保存当前选择、关闭窗口并通知调用方。
    /// </summary>
    protected virtual void OnConfirmClicked()
    {
        if (confirmed)
            return;

        confirmed       = true;
        SelectedOptions = [.. ResultsListNode?.SelectedItems ?? []];
        var selections = new List<T>(SelectedOptions);
        Close();
        ConfirmedSelections?.Invoke(selections);
    }

    /// <summary>
    ///     清空选择并关闭窗口。
    /// </summary>
    protected virtual void OnCancelClicked()
    {
        SelectedOptions = [];
        Close();
    }

    /// <inheritdoc />
    protected override unsafe void OnSetup(AtkUnitBase* addon, Span<AtkValue> atkValueSpan)
    {
        base.OnSetup(addon, atkValueSpan);
        confirmed       = false;
        SelectedOptions = [];

        SearchInputNode = new SearchInputNode
        {
            Height          = CONTROL_HEIGHT,
            OnInputReceived = OnSearchInputReceived,
            OnInputComplete = OnSearchInputComplete,
            OnEscapeEntered = OnCancelClicked,
            NavIndex        = SEARCH_NAV_INDEX,
            NavDown         = RESULTS_NAV_INDEX,
            NavUp           = CONFIRM_NAV_INDEX
        };
        ResultsListNode = new ListNode<T, TNode>
        {
            OptionsList            = [],
            AllowMultipleSelection = AllowMultiselect,
            ItemSpacing            = RESULT_SPACING,
            NavIndex               = RESULTS_NAV_INDEX,
            NavUp                  = SEARCH_NAV_INDEX,
            NavDown                = CONFIRM_NAV_INDEX,
            NavLeft                = SEARCH_NAV_INDEX,
            NavRight               = CONFIRM_NAV_INDEX
        };
        layout = new VerticalListNode
        {
            FitWidth    = true,
            ItemSpacing = CONTENT_SPACING,
            InitialNodes =
            [
                SearchInputNode,
                ResultsListNode,
                new HorizontalListNode
                {
                    Height      = CONTROL_HEIGHT,
                    ItemSpacing = CONTENT_SPACING,
                    InitialNodes =
                    [
                        new TextButtonNode
                        {
                            Size      = new Vector2(BUTTON_WIDTH, CONTROL_HEIGHT),
                            TextId    = CONFIRM_TEXT_ID,
                            SheetType = NodeData.SheetType.Addon,
                            OnClick   = OnConfirmClicked,
                            NavIndex  = CONFIRM_NAV_INDEX,
                            NavUp     = RESULTS_NAV_INDEX,
                            NavDown   = SEARCH_NAV_INDEX,
                            NavLeft   = CANCEL_NAV_INDEX,
                            NavRight  = CANCEL_NAV_INDEX
                        },
                        new TextButtonNode
                        {
                            Size      = new Vector2(BUTTON_WIDTH, CONTROL_HEIGHT),
                            TextId    = CANCEL_TEXT_ID,
                            SheetType = NodeData.SheetType.Addon,
                            OnClick   = OnCancelClicked,
                            NavIndex  = CANCEL_NAV_INDEX,
                            NavUp     = RESULTS_NAV_INDEX,
                            NavDown   = SEARCH_NAV_INDEX,
                            NavLeft   = CONFIRM_NAV_INDEX,
                            NavRight  = CONFIRM_NAV_INDEX
                        }
                    ]
                }
            ]
        };
        layout.AttachNode(this);
        WindowNode?.OnSizeUpdated += UpdateLayout;
        UpdateLayout();
        RefreshOptions();
    }

    /// <inheritdoc />
    protected override unsafe void OnHide(AtkUnitBase* addon)
    {
        if (!confirmed)
            SelectedOptions = [];
        base.OnHide(addon);
    }

    /// <inheritdoc />
    protected override unsafe void OnFinalize(AtkUnitBase* addon)
    {
        WindowNode?.OnSizeUpdated -= UpdateLayout;
        matcher?.Dispose();
        matcher         = null;
        layout          = null;
        SearchInputNode = null;
        ResultsListNode = null;
        base.OnFinalize(addon);
    }

    private void UpdateLayout()
    {
        if (layout is null || ResultsListNode is null)
            return;

        ResultsListNode.Height = Math.Max(0, ContentSize.Y - ((CONTROL_HEIGHT + CONTENT_SPACING) * 2));
        layout.Position        = ContentStartPosition;
        layout.Size            = ContentSize;
    }

    #region 常量

    protected const int NAME_WEIGHT          = 1000;
    protected const int NAME_PINYIN_WEIGHT   = 800;
    protected const int DETAIL_WEIGHT        = 600;
    protected const int DETAIL_PINYIN_WEIGHT = 400;

    private const float CONTROL_HEIGHT    = 28;
    private const float BUTTON_WIDTH      = 100;
    private const float CONTENT_SPACING   = 8;
    private const float RESULT_SPACING    = 2;
    private const int   CONFIRM_TEXT_ID   = 1;
    private const int   CANCEL_TEXT_ID    = 2;
    private const int   SEARCH_NAV_INDEX  = 1;
    private const int   RESULTS_NAV_INDEX = 2;
    private const int   CONFIRM_NAV_INDEX = 10000;
    private const int   CANCEL_NAV_INDEX  = 10001;

    #endregion
}
