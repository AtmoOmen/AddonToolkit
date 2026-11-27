using System.Numerics;
using AddonToolkit.BaseTypes.ComponentNode;
using AddonToolkit.Enums;
using AddonToolkit.Timelines;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Data.Parsing.Uld;
using Lumina.Text.ReadOnly;

namespace AddonToolkit.Nodes;

public unsafe class RadioButtonNode : ComponentNode<AtkComponentRadioButton, AtkUldComponentDataRadioButton>
{
    private readonly ImageNode    unselectedImageNode;
    private readonly ImageNode    selectedImageNode;
    private readonly NineGridNode unselectedTabNode;
    private readonly NineGridNode selectedTabNode;

    private RadioButtonStyle style = RadioButtonStyle.Standard;
    private bool             isComponentInitialized;

    public RadioButtonNode(RadioButtonStyle style = RadioButtonStyle.Standard)
    {
        this.style = style;
        SetInternalComponentType(ComponentType.RadioButton);

        unselectedImageNode = new ImageNode
        {
            NodeId             = 4,
            TexturePath        = RADIO_TEXTURE,
            TextureCoordinates = Vector2.Zero,
            TextureSize        = new Vector2(16.0f, 16.0f),
            Size               = new Vector2(16.0f, 16.0f),
            WrapMode           = WrapMode.Tile
        };
        unselectedImageNode.AttachNode(this);

        selectedImageNode = new ImageNode
        {
            NodeId             = 3,
            TexturePath        = RADIO_TEXTURE,
            TextureCoordinates = new Vector2(16.0f, 0.0f),
            TextureSize        = new Vector2(16.0f, 16.0f),
            Size               = new Vector2(16.0f, 16.0f),
            IsVisible          = false,
            WrapMode           = WrapMode.Tile
        };
        selectedImageNode.AttachNode(this);

        unselectedTabNode = new NineGridNode
        {
            Position           = new Vector2(-2.0f, -1.0f),
            TexturePath        = TAB_TEXTURE,
            TextureCoordinates = Vector2.Zero,
            TextureSize        = new Vector2(88.0f, 26.0f),
            LeftOffset         = 16.0f,
            RightOffset        = 16.0f,
            IsVisible          = false
        };
        unselectedTabNode.AttachNode(this);

        selectedTabNode = new NineGridNode
        {
            Position           = new Vector2(-2.0f, -1.0f),
            TexturePath        = TAB_TEXTURE,
            TextureCoordinates = new Vector2(0.0f,  26.0f),
            TextureSize        = new Vector2(88.0f, 26.0f),
            LeftOffset         = 16.0f,
            RightOffset        = 16.0f,
            IsVisible          = false
        };
        selectedTabNode.AttachNode(this);

        LabelNode = new TextNode
        {
            NodeId             = 2,
            Position           = new Vector2(20.0f, 0.0f),
            Size               = new Vector2(98.0f, 16.0f),
            FontSize           = 14,
            TextColorID        = 8,
            TextOutlineColorID = 7,
            AlignmentType      = AlignmentType.Left
        };
        LabelNode.AttachNode(this);

        ApplyStyle();

        Data->Nodes[0] = LabelNode.NodeId;
        Data->Nodes[1] = style == RadioButtonStyle.Tab ?
                             unselectedTabNode.NodeId :
                             unselectedImageNode.NodeId;
        Data->Nodes[2] = 0;
        Data->Nodes[3] = 0;

        AddEvent(AtkEventType.ButtonClick, ClickHandler);
        InitializeComponentEvents();
        isComponentInitialized = true;
    }

    public TextNode LabelNode { get; }

    public RadioButtonStyle Style
    {
        get => style;
        set
        {
            if (style == value)
                return;

            style = value;
            ApplyStyle();
            UpdateLayout();
        }
    }

    public Action? Callback { get; set; }

    public Action? OnClick
    {
        get => Callback;
        set => Callback = value;
    }

    public bool AutoResizeWidth { get; set; }

    public ReadOnlySeString String
    {
        get => LabelNode.String;
        set
        {
            LabelNode.String = value;

            if (AutoResizeWidth &&
                style == RadioButtonStyle.Standard)
                Width = LabelNode.GetTextDrawSize().X + 24.0f;
        }
    }

    public uint TextId
    {
        get => LabelNode.TextId;
        set => LabelNode.TextId = value;
    }

    public NodeData.SheetType SheetType
    {
        get => LabelNode.SheetType;
        set => LabelNode.SheetType = value;
    }

    public bool IsChecked
    {
        get => Component->IsChecked;
        set => Component->SetChecked(value);
    }

    public bool IsSelected
    {
        get => Component->IsSelected;
        set
        {
            Component->IsSelected = value;

            if (style == RadioButtonStyle.Tab)
            {
                selectedTabNode.IsVisible   = value;
                unselectedTabNode.IsVisible = !value;
            }
            else
                selectedImageNode.IsVisible = value;
        }
    }

    public override Vector2 PreferredSize =>
        style == RadioButtonStyle.Tab ?
            new Vector2(88.0f,  26.0f) :
            new Vector2(120.0f, 20.0f);

    public override Vector2 MinimumSize =>
        style == RadioButtonStyle.Tab ?
            new Vector2(36.0f, 22.0f) :
            new Vector2(20.0f, 16.0f);

    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();
        UpdateLayout();
    }

    private void ClickHandler
    (
        AtkEventListener* thisPtr,
        AtkEventType      eventType,
        int               eventParam,
        AtkEvent*         atkEvent,
        AtkEventData*     atkEventData
    ) =>
        Callback?.Invoke();

    private void ApplyStyle()
    {
        var isTab = style == RadioButtonStyle.Tab;

        unselectedImageNode.ClearTimeline();
        selectedImageNode.ClearTimeline();
        unselectedTabNode.ClearTimeline();
        selectedTabNode.ClearTimeline();
        LabelNode.ClearTimeline();

        unselectedImageNode.IsVisible = !isTab;
        selectedImageNode.IsVisible   = !isTab;
        unselectedTabNode.IsVisible   = isTab;
        selectedTabNode.IsVisible     = isTab;

        Data->Nodes[1] = isTab ?
                             unselectedTabNode.NodeId :
                             unselectedImageNode.NodeId;

        if (isTab)
        {
            LabelNode.Position      = new Vector2(13.0f, 2.0f);
            LabelNode.AlignmentType = AlignmentType.Center;
            LabelNode.TextColorID   = 50;
            BuildTabTimelines();
        }
        else
        {
            LabelNode.Position      = new Vector2(20.0f, 0.0f);
            LabelNode.AlignmentType = AlignmentType.Left;
            LabelNode.TextColorID   = 8;
            BuildStandardTimelines();
        }

        if (isComponentInitialized)
        {
            var labelId = (IsEnabled, IsSelected) switch
            {
                (true, true)   => 8,
                (true, false)  => 1,
                (false, true)  => 14,
                (false, false) => 7
            };

            Timeline?.PlayAnimation(AtkTimelineJumpBehavior.Initialize, labelId, true);
        }
    }

    private void UpdateLayout()
    {
        if (style == RadioButtonStyle.Tab)
        {
            var bgSize = Size + new Vector2(4.0f, 2.0f);
            unselectedTabNode.Size = bgSize;
            selectedTabNode.Size   = bgSize;
            LabelNode.Position     = new Vector2(13.0f, 2.0f);
            LabelNode.Size         = Vector2.Max(Vector2.Zero, new Vector2(Width - 26.0f, Height - 4.0f));
        }
        else
        {
            var iconSize = MathF.Min(16.0f, MathF.Max(12.0f, Height));
            var iconY    = MathF.Max(0.0f, (Height - iconSize) * 0.5f);

            unselectedImageNode.Size     = new Vector2(iconSize, iconSize);
            unselectedImageNode.Position = new Vector2(0.0f,     iconY);
            selectedImageNode.Size       = new Vector2(iconSize, iconSize);
            selectedImageNode.Position   = new Vector2(0.0f,     iconY);

            var labelX = iconSize + 4.0f;
            LabelNode.Position = new Vector2(labelX, 0.0f);
            LabelNode.Size     = Vector2.Max(Vector2.Zero, new Vector2(Width - labelX, Height));
        }
    }

    private void BuildStandardTimelines()
    {
        AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1, 159)
                .AddLabelPair(1,   9,   1)
                .AddLabelPair(10,  19,  2)
                .AddLabelPair(20,  29,  3)
                .AddLabelPair(30,  39,  7)
                .AddLabelPair(40,  49,  6)
                .AddLabelPair(50,  59,  4)
                .AddLabelPair(60,  69,  8)
                .AddLabelPair(70,  79,  9)
                .AddLabelPair(80,  89,  10)
                .AddLabelPair(90,  99,  14)
                .AddLabelPair(100, 109, 13)
                .AddLabelPair(110, 119, 11)
                .AddLabelPair(120, 129, 12)
                .AddLabelPair(130, 139, 5)
                .AddLabelPair(140, 149, 15)
                .AddLabelPair(150, 159, 16)
                .EndFrameSet()
                .Build()
        );

        CollisionNode.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1, 159)
                .AddEmptyFrame(1)
                .EndFrameSet()
                .Build()
        );

        unselectedImageNode.AddTimeline(BuildStandardButtonNodeTimeline(false));
        selectedImageNode.AddTimeline(BuildStandardButtonNodeTimeline(true));
        LabelNode.AddTimeline(BuildLabelTimeline());
    }

    private void BuildTabTimelines()
    {
        AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1, 159)
                .AddLabelPair(1,   9,   1)
                .AddLabelPair(10,  19,  2)
                .AddLabelPair(20,  29,  3)
                .AddLabelPair(30,  39,  7)
                .AddLabelPair(40,  49,  6)
                .AddLabelPair(50,  59,  4)
                .AddLabelPair(60,  69,  8)
                .AddLabelPair(70,  79,  9)
                .AddLabelPair(80,  89,  10)
                .AddLabelPair(90,  99,  14)
                .AddLabelPair(100, 109, 13)
                .AddLabelPair(110, 119, 11)
                .AddLabelPair(120, 129, 12)
                .AddLabelPair(130, 139, 5)
                .AddLabelPair(140, 149, 15)
                .AddLabelPair(150, 159, 16)
                .EndFrameSet()
                .Build()
        );

        CollisionNode.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1, 159)
                .AddEmptyFrame(1)
                .EndFrameSet()
                .Build()
        );

        unselectedTabNode.AddTimeline(BuildStandardButtonNodeTimeline(false));
        selectedTabNode.AddTimeline(BuildStandardButtonNodeTimeline(true));
        LabelNode.AddTimeline(BuildLabelTimeline());
    }

    private static Timeline BuildStandardButtonNodeTimeline(bool selectedOnly)
    {
        var builder = new TimelineBuilder();

        if (!selectedOnly)
        {
            builder
                .AddFrameSetWithFrame(1, 9, 1, alpha: 255, addColor: Vector3.Zero, multiplyColor: new Vector3(100.0f))
                .BeginFrameSet(10, 19)
                .AddFrame(10, alpha: 255, addColor: Vector3.Zero,       multiplyColor: new Vector3(100.0f))
                .AddFrame(12, alpha: 255, addColor: new Vector3(16.0f), multiplyColor: new Vector3(100.0f))
                .EndFrameSet()
                .AddFrameSetWithFrame(20, 29, 20, alpha: 255, addColor: new Vector3(16.0f), multiplyColor: new Vector3(100.0f))
                .AddFrameSetWithFrame(30, 39, 30, alpha: 102, addColor: Vector3.Zero,       multiplyColor: new Vector3(80.0f))
                .AddFrameSetWithFrame(40, 49, 40, alpha: 255, addColor: new Vector3(16.0f), multiplyColor: new Vector3(100.0f))
                .BeginFrameSet(50, 59)
                .AddFrame(50, alpha: 255, addColor: new Vector3(16.0f), multiplyColor: new Vector3(100.0f))
                .AddFrame(52, alpha: 255, addColor: Vector3.Zero,       multiplyColor: new Vector3(100.0f))
                .EndFrameSet();
        }

        builder
            .AddFrameSetWithFrame(60, 69, 60, alpha: 255, addColor: Vector3.Zero, multiplyColor: new Vector3(100.0f))
            .BeginFrameSet(70, 79)
            .AddFrame(70, alpha: 255, addColor: Vector3.Zero,       multiplyColor: new Vector3(100.0f))
            .AddFrame(72, alpha: 255, addColor: new Vector3(16.0f), multiplyColor: new Vector3(100.0f))
            .EndFrameSet()
            .AddFrameSetWithFrame(80,  89,  80,  alpha: 255, addColor: new Vector3(16.0f), multiplyColor: new Vector3(100.0f))
            .AddFrameSetWithFrame(90,  99,  90,  alpha: 102, addColor: Vector3.Zero,       multiplyColor: new Vector3(80.0f))
            .AddFrameSetWithFrame(100, 109, 100, alpha: 255, addColor: new Vector3(16.0f), multiplyColor: new Vector3(100.0f))
            .BeginFrameSet(110, 119)
            .AddFrame(110, alpha: 255, addColor: new Vector3(16.0f), multiplyColor: new Vector3(100.0f))
            .AddFrame(112, alpha: 255, addColor: Vector3.Zero,       multiplyColor: new Vector3(100.0f))
            .EndFrameSet();

        if (selectedOnly)
        {
            builder
                .BeginFrameSet(120, 129)
                .AddFrame(120, alpha: 0,   addColor: new Vector3(16.0f), multiplyColor: new Vector3(100.0f))
                .AddFrame(122, alpha: 255, addColor: new Vector3(16.0f), multiplyColor: new Vector3(100.0f))
                .EndFrameSet()
                .BeginFrameSet(130, 139)
                .AddFrame(130, alpha: 255, addColor: new Vector3(16.0f), multiplyColor: new Vector3(100.0f))
                .AddFrame(132, alpha: 0,   addColor: new Vector3(16.0f), multiplyColor: new Vector3(100.0f))
                .EndFrameSet()
                .BeginFrameSet(140, 149)
                .AddFrame(140, alpha: 0,   addColor: Vector3.Zero, multiplyColor: new Vector3(100.0f))
                .AddFrame(142, alpha: 255, addColor: Vector3.Zero, multiplyColor: new Vector3(100.0f))
                .EndFrameSet()
                .BeginFrameSet(150, 159)
                .AddFrame(150, alpha: 255, addColor: Vector3.Zero, multiplyColor: new Vector3(100.0f))
                .AddFrame(152, alpha: 0,   addColor: Vector3.Zero, multiplyColor: new Vector3(100.0f))
                .EndFrameSet();
        }
        else
        {
            builder
                .AddFrameSetWithFrame(120, 129, 120, alpha: 255, addColor: new Vector3(16.0f), multiplyColor: new Vector3(100.0f))
                .AddFrameSetWithFrame(130, 139, 130, alpha: 255, addColor: new Vector3(16.0f), multiplyColor: new Vector3(100.0f))
                .AddFrameSetWithFrame(140, 149, 140, alpha: 255, addColor: Vector3.Zero,       multiplyColor: new Vector3(100.0f))
                .AddFrameSetWithFrame(150, 159, 150, alpha: 255, addColor: Vector3.Zero,       multiplyColor: new Vector3(100.0f));
        }

        return builder.Build();
    }

    private static Timeline BuildLabelTimeline() =>
        new TimelineBuilder()
            .AddFrameSetWithFrame(1,   29,  1,   alpha: 255, addColor: Vector3.Zero, multiplyColor: new Vector3(100.0f))
            .AddFrameSetWithFrame(30,  39,  30,  alpha: 102, addColor: Vector3.Zero, multiplyColor: new Vector3(80.0f))
            .AddFrameSetWithFrame(40,  89,  40,  alpha: 255, addColor: Vector3.Zero, multiplyColor: new Vector3(100.0f))
            .AddFrameSetWithFrame(90,  99,  90,  alpha: 102, addColor: Vector3.Zero, multiplyColor: new Vector3(80.0f))
            .AddFrameSetWithFrame(100, 159, 100, alpha: 255, addColor: Vector3.Zero, multiplyColor: new Vector3(100.0f))
            .Build();

    #region 常量

    private const string RADIO_TEXTURE = "ui/uld/RadioButtonA.tex";
    private const string TAB_TEXTURE   = "ui/uld/TabButtonA.tex";

    #endregion
}
