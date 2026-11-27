using System.Numerics;
using FFXIVClientStructs.FFXIV.Component.GUI;
using AddonToolkit.Classes;
using AddonToolkit.Interfaces;
using AddonToolkit.Timelines;
using Lumina.Text.ReadOnly;

namespace AddonToolkit.Nodes;

/// <summary>
///     Custom implementation of a tab bar.
/// </summary>
public class TabBarNode : ResNode, IControllerNavigable, ILayoutUpdatable
{
    private readonly List<TabBarRadioButtonNode> radioButtons = [];

    /// <summary>
    ///     Constructs a new <see cref="TabBarNode" />
    /// </summary>
    public TabBarNode() =>
        BuildTimelines();

    /// <summary>
    ///     Gets a read only collection of the tab buttons contained in this bar.
    /// </summary>
    public IReadOnlyList<TabBarRadioButtonNode> TabButtons => radioButtons;

    /// <summary>
    ///     获取当前选中页签的索引；未选中任何页签时返回 -1。
    /// </summary>
    public int SelectedIndex => radioButtons.FindIndex(button => button.IsSelected);

    /// <summary>
    ///     Sets the initial nodes that this list will use.
    /// </summary>
    public ICollection<TabBarEntry> InitialEntries
    {
        init
        {
            foreach (var tabBarEntry in value)
                AddTab(tabBarEntry);
        }
    }

    /// <inheritdoc />
    public int NavIndex
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            RecalculateLayout();
        }
    }

    /// <inheritdoc />
    public int NavLeft { get; set; }

    /// <inheritdoc />
    public int NavRight { get; set; }

    /// <inheritdoc />
    public int NavUp
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            RecalculateLayout();
        }
    }

    /// <inheritdoc />
    public int NavDown
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
            RecalculateLayout();
        }
    }

    /// <summary>
    ///     按索引选中对应页签。
    /// </summary>
    public void SelectTab(int index)
    {
        if ((uint)index >= (uint)radioButtons.Count)
            return;

        ClickHandler(radioButtons[index]);
    }

    /// <summary>
    ///     Selects the tab matching the given label.
    /// </summary>
    public void SelectTab
    (
        ReadOnlySeString label
    )
    {
        var button = radioButtons.FirstOrDefault(button => button.String == label);

        if (button is null)
            return;

        ClickHandler(button);
    }

    /// <summary>
    ///     按索引设置页签的启用状态。
    /// </summary>
    public void SetTabEnabled(int index, bool isEnabled)
    {
        if ((uint)index >= (uint)radioButtons.Count)
            return;

        var button = radioButtons[index];
        button.IsEnabled = isEnabled;
        button.MultiplyColor = isEnabled ?
                                   Vector3.One :
                                   DisabledMultiplyColor;
    }

    /// <summary>
    ///     按索引禁用对应页签。
    /// </summary>
    public void DisableTab(int index) =>
        SetTabEnabled(index, false);

    /// <summary>
    ///     Disables a tab matching the given label, the tab won't be selectable or interactable.
    /// </summary>
    public void DisableTab
    (
        ReadOnlySeString label
    )
    {
        var button = radioButtons.FirstOrDefault(button => button.String == label);

        if (button is null)
            return;

        button.IsEnabled     = false;
        button.MultiplyColor = DisabledMultiplyColor;
    }

    /// <summary>
    ///     按索引启用对应页签。
    /// </summary>
    public void EnableTab(int index) =>
        SetTabEnabled(index, true);

    /// <summary>
    ///     Enables a tab matching the given label.
    /// </summary>
    public void EnableTab
    (
        ReadOnlySeString label
    )
    {
        var button = radioButtons.FirstOrDefault(button => button.String == label);

        if (button is null)
            return;

        button.IsEnabled     = true;
        button.MultiplyColor = Vector3.One;
    }

    /// <summary>
    ///     Toggles a tab matching the given label's enabled/disabled state.
    /// </summary>
    /// <param name="label"></param>
    public void ToggleTab
    (
        ReadOnlySeString label
    )
    {
        var button = radioButtons.FirstOrDefault(button => button.String == label);

        if (button is null)
            return;

        button.IsEnabled = !button.IsEnabled;

        button.MultiplyColor = button.IsEnabled ?
                                   Vector3.One :
                                   DisabledMultiplyColor;
    }

    /// <summary>
    ///     按索引移除对应页签。
    /// </summary>
    public void RemoveTab(int index)
    {
        if ((uint)index >= (uint)radioButtons.Count)
            return;

        var button = radioButtons[index];
        button.Dispose();
        radioButtons.RemoveAt(index);
        RecalculateLayout();
    }

    /// <summary>
    ///     Removes a tab matching the given label.
    /// </summary>
    /// <param name="label"></param>
    public void RemoveTab
    (
        ReadOnlySeString label
    )
    {
        var button = radioButtons.FirstOrDefault(button => button.String == label);

        if (button is null)
            return;

        button.Dispose();
        radioButtons.Remove(button);
        RecalculateLayout();
    }

    /// <summary>
    ///     Clear all tab nodes.
    /// </summary>
    public void Clear()
    {
        foreach (var node in radioButtons)
            node.Dispose();

        radioButtons.Clear();
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();
        RecalculateLayout();
    }

    /// <summary>
    ///     Add a new tab via <see cref="TabBarEntry" />.
    /// </summary>
    public void AddTab
    (
        TabBarEntry entry
    )
    {
        var newButton = new TabBarRadioButtonNode
        {
            Height      = Height,
            String      = entry.Label,
            TextId      = entry.TextId,
            SheetType   = entry.SheetType,
            OnClick     = entry.OnClick,
            IsEnabled   = entry.IsEnabled,
            TextTooltip = entry.Tooltip ?? string.Empty,
            MultiplyColor = entry.IsEnabled ?
                                Vector3.One :
                                DisabledMultiplyColor
        };

        newButton.AddEvent(AtkEventType.ButtonClick, () => ClickHandler(newButton));

        radioButtons.Add(newButton);
        newButton.AttachNode(this);

        if (radioButtons.Count is 1 &&
            entry.IsEnabled)
        {
            newButton.IsChecked  = true;
            newButton.IsSelected = true;
        }

        RecalculateLayout();
    }

    /// <summary>
    ///     Add a new tab with the provided callback and option tooltip.
    /// </summary>
    public void AddTab
    (
        ReadOnlySeString  label,
        Action            callback,
        ReadOnlySeString? tooltip   = null,
        bool              isEnabled = true
    )
    {
        var newButton = new TabBarRadioButtonNode
        {
            Height      = Height,
            String      = label,
            OnClick     = callback,
            IsEnabled   = isEnabled,
            TextTooltip = tooltip ?? string.Empty,
            MultiplyColor = isEnabled ?
                                Vector3.One :
                                DisabledMultiplyColor
        };

        newButton.AddEvent(AtkEventType.ButtonClick, () => ClickHandler(newButton));

        radioButtons.Add(newButton);
        newButton.AttachNode(this);

        if (radioButtons.Count is 1 &&
            isEnabled)
        {
            newButton.IsChecked  = true;
            newButton.IsSelected = true;
        }

        RecalculateLayout();
    }

    /// <inheritdoc />
    public void RecalculateLayout()
    {
        if (radioButtons.Count is 0 ||
            Width  <= 0             ||
            Height <= 0)
            return;

        var step = Width / radioButtons.Count;

        for (var index = 0; index < radioButtons.Count; index++)
        {
            var button = radioButtons[index];

            button.Width  = step           + 5.0f;
            button.X      = (step * index) - 2.5f;
            button.Height = Height;

            if (index is 0)
            {
                button.X     = 0;
                button.Width = step + 2.5f;
            }
            else if (index == radioButtons.Count - 1)
                button.Width = step + 2.5f;

            if (NavIndex is not 0)
            {
                button.NavIndex = NavIndex + index;

                if (index is 0)
                    button.NavLeft = radioButtons.Count - 1 + NavIndex;
                else
                    button.NavLeft = index - 1 + NavIndex;

                if (index == radioButtons.Count - 1)
                    button.NavRight = NavIndex;
                else
                    button.NavRight = index + 1 + NavIndex;

                button.NavUp   = NavUp;
                button.NavDown = NavDown;
            }
        }
    }

    private void ClickHandler
    (
        TabBarRadioButtonNode button
    )
    {
        if (!button.IsEnabled)
            return;

        foreach (var radioButton in radioButtons)
        {
            radioButton.IsChecked  = false;
            radioButton.IsSelected = false;
        }

        button.IsChecked  = true;
        button.IsSelected = true;
    }

    private void BuildTimelines() =>
        AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1, 20)
                .AddLabel(1,  101, AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(11, 102, AtkTimelineJumpBehavior.PlayOnce, 0)
                .EndFrameSet()
                .Build()
        );

    #region 常量

    private static readonly Vector3 DisabledMultiplyColor = new(0.6f, 0.6f, 0.6f);

    #endregion
}
