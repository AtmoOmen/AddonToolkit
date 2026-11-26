using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Data.Parsing.Uld;

namespace AddonToolkit.Nodes;

/// <summary>
///     编辑单个条目的配置，未选择条目时显示游戏提供的选择提示。
/// </summary>
/// <typeparam name="T">需要编辑的条目类型。</typeparam>
public abstract class EntryConfigurationNode<T> : LayoutNodeBase where T : class
{
    private readonly FittedContentNode layout;

    /// <summary>
    ///     创建条目配置区域及未选择条目时的提示。
    /// </summary>
    protected EntryConfigurationNode()
    {
        SelectAnItemTextNode = new TextNode
        {
            TextId        = SELECT_ENTRY_TEXT_ID,
            SheetType     = NodeData.SheetType.Addon,
            AlignmentType = AlignmentType.Center
        };
        ConfigurationContentNode = new VerticalListNode
        {
            FitWidth  = true,
            IsVisible = false
        };
        layout = new FittedContentNode
        {
            InitialNodes = [SelectAnItemTextNode, ConfigurationContentNode]
        };
        layout.AttachNode(this);
    }

    /// <summary>
    ///     获取或设置编辑条目后用于保存配置的回调。
    /// </summary>
    public Action? SaveConfig { get; set; }

    /// <summary>
    ///     获取未选择条目时显示的提示节点。
    /// </summary>
    protected TextNode SelectAnItemTextNode { get; }

    /// <summary>
    ///     获取承载条目配置控件的纵向布局容器。
    /// </summary>
    protected VerticalListNode ConfigurationContentNode { get; }

    /// <summary>
    ///     切换正在编辑的条目；传入空值时清空编辑状态并显示选择提示。
    /// </summary>
    /// <param name="entry">需要编辑的条目，或用于取消选择的空值。</param>
    public void SelectEntry(T? entry)
    {
        ConfigurationContentNode.IsVisible = entry is not null;
        SelectAnItemTextNode.IsVisible     = entry is null;

        if (entry is null)
            ClearEntryData();
        else
            PopulateEntryData(entry);

        RecalculateLayout();
    }

    /// <summary>
    ///     将所选条目的数据填入配置控件。
    /// </summary>
    /// <param name="entry">当前需要编辑的条目。</param>
    protected abstract void PopulateEntryData(T entry);

    /// <summary>
    ///     取消选择时清空配置控件持有的条目数据。
    /// </summary>
    protected virtual void ClearEntryData()
    {
    }

    /// <inheritdoc />
    protected override void RecalculateLayoutCore()
    {
        layout.Size = Size;
        layout.RecalculateLayout();
    }

    #region 常量

    private const uint SELECT_ENTRY_TEXT_ID = 1818;

    #endregion
}
