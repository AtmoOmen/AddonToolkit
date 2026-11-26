using System.Numerics;
using AddonToolkit.Classes;
using AddonToolkit.Enums;
using AddonToolkit.Interfaces;

namespace AddonToolkit.Nodes;

/// <summary>
///     使用两个并排的整数输入框依次编辑 X、Y 分量，高度固定为 24 像素。
/// </summary>
public class Vector2InputNode : ResNode, IControllerNavigable
{
    private readonly FlexLayoutNode layout;
    private          Vector2        currentValue;

    /// <summary>
    ///     创建无标签的单行双分量输入控件。
    /// </summary>
    public Vector2InputNode()
    {
        WidthInputNode = new NumericInputNode
        {
            OnValueUpdate = value => Value = Value with { X = value }
        };
        HeightInputNode = new NumericInputNode
        {
            OnValueUpdate = value => Value = Value with { Y = value }
        };
        layout = new FlexLayoutNode
        {
            Orientation = LayoutOrientation.Horizontal,
            CrossAlign  = LayoutAlignment.Stretch,
            Height      = CONTENT_HEIGHT
        };
        layout.AddNode(WidthInputNode,  LayoutItemOptions.FillWidth);
        layout.AddNode(HeightInputNode, LayoutItemOptions.FillWidth);
        layout.AttachNode(this);
        Height = CONTENT_HEIGHT;
    }

    /// <summary>
    ///     获取或设置整数化并按各分量范围钳制后的值；实际值变化时只触发一次回调。
    /// </summary>
    public Vector2 Value
    {
        get => currentValue;
        set
        {
            var previous = currentValue;
            SetValueSilent(value);
            if (currentValue != previous)
                OnValueChanged?.Invoke(currentValue);
        }
    }

    /// <summary>
    ///     获取或设置数值变化时的回调，参数为更新完成后的两个分量。
    /// </summary>
    public Action<Vector2>? OnValueChanged { get; set; }

    /// <summary>
    ///     获取或设置各分量的最小整数值，默认为零；设置后同步钳制当前值。
    /// </summary>
    public Vector2 MinValue
    {
        get => new(WidthInputNode.Min, HeightInputNode.Min);
        set
        {
            WidthInputNode.Min  = int.CreateSaturating(value.X);
            HeightInputNode.Min = int.CreateSaturating(value.Y);
            Value               = currentValue;
        }
    }

    /// <summary>
    ///     获取或设置各分量的最大整数值，默认为整数上限；设置后同步钳制当前值。
    /// </summary>
    public Vector2 MaxValue
    {
        get => new(WidthInputNode.Max, HeightInputNode.Max);
        set
        {
            WidthInputNode.Max  = int.CreateSaturating(value.X);
            HeightInputNode.Max = int.CreateSaturating(value.Y);
            Value               = currentValue;
        }
    }

    /// <summary>
    ///     获取编辑第一个分量的整数输入框。
    /// </summary>
    protected NumericInputNode WidthInputNode { get; }

    /// <summary>
    ///     获取编辑第二个分量的整数输入框。
    /// </summary>
    protected NumericInputNode HeightInputNode { get; }

    /// <inheritdoc />
    public int NavIndex
    {
        get;
        set
        {
            field = value;
            UpdateNavigation();
        }
    }

    /// <inheritdoc />
    public int NavUp
    {
        get;
        set
        {
            field = value;
            UpdateNavigation();
        }
    }

    /// <inheritdoc />
    public int NavDown
    {
        get;
        set
        {
            field = value;
            UpdateNavigation();
        }
    }

    /// <inheritdoc />
    public int NavLeft
    {
        get;
        set
        {
            field = value;
            UpdateNavigation();
        }
    }

    /// <inheritdoc />
    public int NavRight
    {
        get;
        set
        {
            field = value;
            UpdateNavigation();
        }
    }

    /// <summary>
    ///     更新两个分量及输入框显示，不触发数值变化回调；小数部分被截断，超界值由输入框钳制。
    /// </summary>
    /// <param name="value">需要显示的双分量值。</param>
    public void SetValueSilent(Vector2 value)
    {
        WidthInputNode.SetValueSilent(int.CreateSaturating(value.X));
        HeightInputNode.SetValueSilent(int.CreateSaturating(value.Y));
        currentValue = new Vector2(WidthInputNode.Value, HeightInputNode.Value);
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();
        Height      = CONTENT_HEIGHT;
        layout.Size = Size;
        UpdateNavigation();
    }

    private void UpdateNavigation()
    {
        WidthInputNode.NavIndex = NavIndex;
        HeightInputNode.NavIndex = NavIndex == 0 ?
                                       0 :
                                       NavIndex + 1;
        WidthInputNode.NavUp     = NavUp;
        HeightInputNode.NavUp    = NavUp;
        WidthInputNode.NavDown   = NavDown;
        HeightInputNode.NavDown  = NavDown;
        WidthInputNode.NavLeft   = NavLeft;
        WidthInputNode.NavRight  = HeightInputNode.NavIndex;
        HeightInputNode.NavLeft  = NavIndex;
        HeightInputNode.NavRight = NavRight;
    }

    #region 常量

    private const float CONTENT_HEIGHT = 24;

    #endregion
}
