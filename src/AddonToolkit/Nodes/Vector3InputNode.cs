using System.Numerics;
using AddonToolkit.Classes;
using AddonToolkit.Enums;
using AddonToolkit.Interfaces;

namespace AddonToolkit.Nodes;

/// <summary>
///     使用三个并排的整数输入框依次编辑 X、Y、Z 分量，高度固定为 24 像素。
/// </summary>
public class Vector3InputNode : ResNode, IControllerNavigable
{
    private readonly FlexLayoutNode layout;
    private          Vector3        currentValue;

    /// <summary>
    ///     创建无标签的单行三分量输入控件。
    /// </summary>
    public Vector3InputNode()
    {
        XInputNode = new NumericInputNode
        {
            OnValueUpdate = value => Value = Value with { X = value }
        };
        YInputNode = new NumericInputNode
        {
            OnValueUpdate = value => Value = Value with { Y = value }
        };
        ZInputNode = new NumericInputNode
        {
            OnValueUpdate = value => Value = Value with { Z = value }
        };
        layout = new FlexLayoutNode
        {
            Orientation = LayoutOrientation.Horizontal,
            CrossAlign  = LayoutAlignment.Stretch,
            Height      = CONTENT_HEIGHT
        };
        layout.AddNode(XInputNode, LayoutItemOptions.FillWidth);
        layout.AddNode(YInputNode, LayoutItemOptions.FillWidth);
        layout.AddNode(ZInputNode, LayoutItemOptions.FillWidth);
        layout.AttachNode(this);
        Height = CONTENT_HEIGHT;
    }

    /// <summary>
    ///     获取或设置整数化并按各分量范围钳制后的值；实际值变化时只触发一次回调。
    /// </summary>
    public Vector3 Value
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
    ///     获取或设置数值变化时的回调，参数为更新完成后的三个分量。
    /// </summary>
    public Action<Vector3>? OnValueChanged { get; set; }

    /// <summary>
    ///     获取或设置各分量的最小整数值，默认为零；设置后同步钳制当前值。
    /// </summary>
    public Vector3 MinValue
    {
        get => new(XInputNode.Min, YInputNode.Min, ZInputNode.Min);
        set
        {
            XInputNode.Min = int.CreateSaturating(value.X);
            YInputNode.Min = int.CreateSaturating(value.Y);
            ZInputNode.Min = int.CreateSaturating(value.Z);
            Value          = currentValue;
        }
    }

    /// <summary>
    ///     获取或设置各分量的最大整数值，默认为整数上限；设置后同步钳制当前值。
    /// </summary>
    public Vector3 MaxValue
    {
        get => new(XInputNode.Max, YInputNode.Max, ZInputNode.Max);
        set
        {
            XInputNode.Max = int.CreateSaturating(value.X);
            YInputNode.Max = int.CreateSaturating(value.Y);
            ZInputNode.Max = int.CreateSaturating(value.Z);
            Value          = currentValue;
        }
    }

    /// <summary>
    ///     获取编辑 X 分量的整数输入框。
    /// </summary>
    protected NumericInputNode XInputNode { get; }

    /// <summary>
    ///     获取编辑 Y 分量的整数输入框。
    /// </summary>
    protected NumericInputNode YInputNode { get; }

    /// <summary>
    ///     获取编辑 Z 分量的整数输入框。
    /// </summary>
    protected NumericInputNode ZInputNode { get; }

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
    ///     更新三个分量及输入框显示，不触发数值变化回调；小数部分被截断，超界值由输入框钳制。
    /// </summary>
    /// <param name="value">需要显示的三分量值。</param>
    public void SetValueSilent(Vector3 value)
    {
        XInputNode.SetValueSilent(int.CreateSaturating(value.X));
        YInputNode.SetValueSilent(int.CreateSaturating(value.Y));
        ZInputNode.SetValueSilent(int.CreateSaturating(value.Z));
        currentValue = new Vector3(XInputNode.Value, YInputNode.Value, ZInputNode.Value);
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
        XInputNode.NavIndex = NavIndex;
        YInputNode.NavIndex = NavIndex == 0 ?
                                  0 :
                                  NavIndex + 1;
        ZInputNode.NavIndex = NavIndex == 0 ?
                                  0 :
                                  NavIndex + 2;
        XInputNode.NavUp    = NavUp;
        YInputNode.NavUp    = NavUp;
        ZInputNode.NavUp    = NavUp;
        XInputNode.NavDown  = NavDown;
        YInputNode.NavDown  = NavDown;
        ZInputNode.NavDown  = NavDown;
        XInputNode.NavLeft  = NavLeft;
        XInputNode.NavRight = YInputNode.NavIndex;
        YInputNode.NavLeft  = XInputNode.NavIndex;
        YInputNode.NavRight = ZInputNode.NavIndex;
        ZInputNode.NavLeft  = YInputNode.NavIndex;
        ZInputNode.NavRight = NavRight;
    }

    #region 常量

    private const float CONTENT_HEIGHT = 24;

    #endregion
}
