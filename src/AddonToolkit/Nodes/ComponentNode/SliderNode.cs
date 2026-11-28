using System.Globalization;
using System.Numerics;
using AddonToolkit.BaseTypes.ComponentNode;
using AddonToolkit.Internal.Parts;
using AddonToolkit.Timelines;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Nodes;

public unsafe class SliderNode : ComponentNode<AtkComponentSlider, AtkUldComponentDataSlider>
{
    private readonly NineGridNode               progressTextureNode;
    private readonly SliderBackgroundButtonNode backgroundButtonNode;
    private readonly SliderForegroundButtonNode foregroundButtonNode;

    private int              decimalDigits;
    private float            scaleFactor = 1.0f;
    private NumberFormatInfo formatInfo  = new() { NumberDecimalDigits = 0 };
    private bool             showValue   = true;

    public SliderNode()
    {
        SetInternalComponentType(ComponentType.Slider);

        backgroundButtonNode = new SliderBackgroundButtonNode();
        backgroundButtonNode.AttachNode(this);

        progressTextureNode = new NineGridNode
        {
            TexturePath        = SLIDER_TEXTURE,
            TextureCoordinates = new Vector2(16.0f, 8.0f),
            TextureSize        = new Vector2(40.0f, 7.0f),
            Height             = 7.0f,
            Y                  = 4.0f,
            LeftOffset         = 8.0f,
            RightOffset        = 8.0f
        };
        progressTextureNode.AttachNode(this);

        foregroundButtonNode = new SliderForegroundButtonNode
        {
            Size = new Vector2(16.0f, 16.0f)
        };
        foregroundButtonNode.AttachNode(this);

        ValueNode = new TextNode
        {
            Size          = new Vector2(24.0f, 16.0f),
            FontType      = FontType.Axis,
            FontSize      = 12,
            AlignmentType = AlignmentType.TopLeft,
            TextFlags     = TextFlags.AutoAdjustNodeSize
        };
        ValueNode.AttachNode(this);

        Data->Step     = 1;
        Data->Min      = 0;
        Data->Max      = 100;
        Data->OfffsetL = 4;
        Data->OffsetR  = 50;

        Data->Nodes[0] = progressTextureNode.NodeId;
        Data->Nodes[1] = foregroundButtonNode.NodeId;
        Data->Nodes[2] = ValueNode.NodeId;
        Data->Nodes[3] = backgroundButtonNode.NodeId;

        BuildTimelines();
        InitializeComponentEvents();

        Component->SliderSize = 220;
        Component->OffsetR    = 50;
        Component->OffsetL    = 4;

        AddEvent(AtkEventType.SliderValueUpdate, ValueChangedHandler);
        FocusNode = foregroundButtonNode;
    }

    public TextNode ValueNode { get; }

    public Action<float>? OnValueChanged { get; set; }

    public int DecimalDigits
    {
        get => decimalDigits;
        set
        {
            var clamped = Math.Clamp(value, 0, 4);
            if (decimalDigits == clamped)
                return;

            var oldMin   = Min;
            var oldMax   = Max;
            var oldStep  = Step;
            var oldValue = Value;

            decimalDigits = clamped;
            scaleFactor   = MathF.Pow(10.0f, clamped);
            formatInfo    = new NumberFormatInfo { NumberDecimalDigits = clamped };

            SyncValueNodeBinding();

            Component->SetMinValue(ToNative(oldMin));
            Component->SetMaxValue(ToNative(oldMax));
            Component->Steps = Math.Max(1, ToNative(oldStep));
            Component->SetValue(ToNative(oldValue), false);
            UpdateFormattedText();
        }
    }

    public bool ShowValue
    {
        get => showValue;
        set
        {
            if (showValue == value)
                return;

            showValue = value;
            SyncValueNodeBinding();
            UpdateLayout();
            Component->SetValue(Component->Value, false);
            UpdateFormattedText();
        }
    }

    public float Min
    {
        get => Component->MinValue / scaleFactor;
        set => Component->SetMinValue(ToNative(value));
    }

    public float Max
    {
        get => Component->MaxValue / scaleFactor;
        set => Component->SetMaxValue(ToNative(value));
    }

    public float Step
    {
        get => Component->Steps / scaleFactor;
        set => Component->Steps = Math.Max(1, ToNative(value));
    }

    public float Value
    {
        get => Component->Value / scaleFactor;
        set
        {
            Component->SetValue(ToNative(value));
            UpdateFormattedText();
        }
    }

    public int IntValue
    {
        get => (int)MathF.Round(Value);
        set => Value = value;
    }

    public override Vector2 PreferredSize => new(220.0f, 20.0f);

    public override Vector2 MinimumSize => new(80.0f, 16.0f);

    public void SetValueSilent(float value)
    {
        Component->SetValue(ToNative(value), false);
        UpdateFormattedText();
    }

    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();
        UpdateLayout();
        Component->SetValue(Component->Value, false);
    }

    protected override void OnReceiveEvent
    (
        AtkComponentBase* component,
        AtkEventType      eventType,
        int               eventParam,
        AtkEvent*         atkEvent,
        AtkEventData*     atkEventData
    )
    {
        base.OnReceiveEvent(component, eventType, eventParam, atkEvent, atkEventData);

        if (showValue &&
            decimalDigits > 0)
            UpdateFormattedText();
    }

    private int ToNative(float value) =>
        (int)MathF.Round(value * scaleFactor);

    private void ValueChangedHandler()
    {
        UpdateFormattedText();
        OnValueChanged?.Invoke(Value);
    }

    private void UpdateFormattedText()
    {
        if (!showValue)
        {
            ValueNode.String = string.Empty;
            return;
        }

        if (decimalDigits > 0)
            ValueNode.String = string.Format(formatInfo, "{0:F}", Value);
    }

    private void SyncValueNodeBinding()
    {
        Data->Nodes[2] = showValue && decimalDigits == 0 ?
                             ValueNode.NodeId :
                             0;
        ValueNode.IsVisible = showValue;
        ValueNode.FontSize = showValue ?
                                 VALUE_FONT_SIZE :
                                 (byte)0;

        if (!showValue)
            ValueNode.String = string.Empty;
    }

    private void UpdateLayout()
    {
        var trackHeight = MathF.Max(4.0f, Height                 * 0.5f);
        var trackY      = MathF.Max(0.0f, (Height - trackHeight) * 0.5f);
        var handleSize  = MathF.Max(8.0f, Height - 4.0f);

        float trackX;
        float trackWidth;
        short offsetL;
        short offsetR;

        if (showValue)
        {
            trackX     = 0.0f;
            trackWidth = MathF.Max(0.0f, Width - VALUE_AREA_WIDTH);
            offsetL    = DEFAULT_OFFSET_LEFT;
            offsetR    = DEFAULT_OFFSET_RIGHT;
        }
        else
        {
            var halfHandle = MathF.Ceiling(handleSize * 0.5f);
            trackX     = MathF.Max(0.0f, halfHandle - DEFAULT_OFFSET_LEFT);
            trackWidth = MathF.Max(0.0f, Width      - (trackX * 2.0f));
            offsetL    = (short)halfHandle;
            offsetR    = (short)halfHandle;
        }

        backgroundButtonNode.Size     = new Vector2(trackWidth, trackHeight);
        backgroundButtonNode.Position = new Vector2(trackX,     trackY);

        progressTextureNode.Size     = new Vector2(0.0f,   MathF.Max(1.0f, trackHeight - 1.0f));
        progressTextureNode.Position = new Vector2(trackX, trackY);

        foregroundButtonNode.Size     = new Vector2(handleSize, handleSize);
        foregroundButtonNode.Position = new Vector2(0.0f,       MathF.Max(0.0f, (Height - handleSize) * 0.5f));

        ValueNode.Size     = new Vector2(0.0f,                                        Height);
        ValueNode.Position = new Vector2(MathF.Max(0.0f, Width - VALUE_LABEL_OFFSET), 0.0f);

        Data->OfffsetL        = offsetL;
        Data->OffsetR         = offsetR;
        Component->OffsetL    = offsetL;
        Component->OffsetR    = offsetR;
        Component->SliderSize = (short)MathF.Max(0.0f, Width);
    }

    private void BuildTimelines()
    {
        AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1, 30)
                .AddLabel(1,  17, AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(11, 18, AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(21, 7,  AtkTimelineJumpBehavior.PlayOnce, 0)
                .EndFrameSet()
                .Build()
        );

        progressTextureNode.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1, 20)
                .AddFrame(1, alpha: 255)
                .EndFrameSet()
                .BeginFrameSet(21, 30)
                .AddFrame(21, alpha: 127)
                .EndFrameSet()
                .Build()
        );

        ValueNode.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1, 20)
                .AddFrame(1, alpha: 255)
                .EndFrameSet()
                .BeginFrameSet(21, 30)
                .AddFrame(21, alpha: 153)
                .EndFrameSet()
                .Build()
        );
    }

    #region 常量

    private const string SLIDER_TEXTURE       = "ui/uld/SliderGaugeHorizontalA.tex";
    private const float  VALUE_AREA_WIDTH     = 43.0f;
    private const float  VALUE_LABEL_OFFSET   = 38.0f;
    private const byte   VALUE_FONT_SIZE      = 12;
    private const short  DEFAULT_OFFSET_LEFT  = 4;
    private const short  DEFAULT_OFFSET_RIGHT = 50;

    #endregion
}
