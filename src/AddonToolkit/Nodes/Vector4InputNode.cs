using System.Numerics;
using AddonToolkit.Classes;
using AddonToolkit.Enums;
using AddonToolkit.Interfaces;

namespace AddonToolkit.Nodes;

/// <summary>
///     使用四个并排的整数输入框依次编辑 X、Y、Z、W 分量，高度固定为 24 像素。
/// </summary>
public class Vector4InputNode : ResNode, IControllerNavigable
{
    private readonly FlexLayoutNode   layout;
    private readonly Vector2InputNode firstInputs;
    private readonly Vector2InputNode secondInputs;
    private          Vector4          currentValue;
    private          bool             updatingRange;

    /// <summary>
    ///     创建无标签的单行四分量输入控件。
    /// </summary>
    public Vector4InputNode()
    {
        firstInputs = new Vector2InputNode
        {
            OnValueChanged = value =>
            {
                if (!updatingRange)
                    Value = currentValue with
                    {
                        X = value.X,
                        Y = value.Y
                    };
            }
        };
        secondInputs = new Vector2InputNode
        {
            OnValueChanged = value =>
            {
                if (!updatingRange)
                    Value = currentValue with
                    {
                        Z = value.X,
                        W = value.Y
                    };
            }
        };
        layout = new FlexLayoutNode
        {
            Orientation = LayoutOrientation.Horizontal,
            CrossAlign  = LayoutAlignment.Stretch
        };
        layout.AddNode(firstInputs,  LayoutItemOptions.FillWidth);
        layout.AddNode(secondInputs, LayoutItemOptions.FillWidth);
        layout.AttachNode(this);
        Height = CONTENT_HEIGHT;
    }

    /// <summary>
    ///     获取或设置 X、Y、Z、W 四个分量；数值整数化并按范围钳制后发生变化时只触发一次回调。
    /// </summary>
    public Vector4 Value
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
    ///     获取或设置数值变化回调，参数依次表示 X、Y、Z、W。
    /// </summary>
    public Action<Vector4>? OnValueChanged { get; set; }

    /// <summary>
    ///     获取或设置各分量的最小整数值，设置完成后统一钳制当前值并通知变化。
    /// </summary>
    public Vector4 MinValue
    {
        get => new
        (
            firstInputs.MinValue.X,
            firstInputs.MinValue.Y,
            secondInputs.MinValue.X,
            secondInputs.MinValue.Y
        );
        set => SetRange(value, true);
    }

    /// <summary>
    ///     获取或设置各分量的最大整数值，设置完成后统一钳制当前值并通知变化。
    /// </summary>
    public Vector4 MaxValue
    {
        get => new
        (
            firstInputs.MaxValue.X,
            firstInputs.MaxValue.Y,
            secondInputs.MaxValue.X,
            secondInputs.MaxValue.Y
        );
        set => SetRange(value, false);
    }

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
    ///     按 X、Y、Z、W 顺序同步四个整数分量，不触发数值变化回调。
    /// </summary>
    /// <param name="value">需要显示的四分量值。</param>
    public void SetValueSilent(Vector4 value)
    {
        firstInputs.SetValueSilent(new Vector2(value.X,  value.Y));
        secondInputs.SetValueSilent(new Vector2(value.Z, value.W));
        currentValue = new Vector4
        (
            firstInputs.Value.X,
            firstInputs.Value.Y,
            secondInputs.Value.X,
            secondInputs.Value.Y
        );
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();
        Height      = CONTENT_HEIGHT;
        layout.Size = Size;
    }

    private void SetRange(Vector4 value, bool minimum)
    {
        updatingRange = true;

        try
        {
            if (minimum)
            {
                firstInputs.MinValue  = new Vector2(value.X, value.Y);
                secondInputs.MinValue = new Vector2(value.Z, value.W);
            }
            else
            {
                firstInputs.MaxValue  = new Vector2(value.X, value.Y);
                secondInputs.MaxValue = new Vector2(value.Z, value.W);
            }
        }
        finally
        {
            updatingRange = false;
        }

        Value = currentValue;
    }

    private void UpdateNavigation()
    {
        firstInputs.NavIndex = NavIndex;
        secondInputs.NavIndex = NavIndex == 0 ?
                                    0 :
                                    NavIndex + 2;
        firstInputs.NavUp    = NavUp;
        secondInputs.NavUp   = NavUp;
        firstInputs.NavDown  = NavDown;
        secondInputs.NavDown = NavDown;
        firstInputs.NavLeft  = NavLeft;
        secondInputs.NavLeft = NavIndex == 0 ?
                                   0 :
                                   NavIndex + 1;
        firstInputs.NavRight  = secondInputs.NavIndex;
        secondInputs.NavRight = NavRight;
    }

    #region 常量

    private const float CONTENT_HEIGHT = 24;

    #endregion
}
