using System.Numerics;
using AddonToolkit.Enums;
using AddonToolkit.Presets;
using AddonToolkit.Styles;
using AddonToolkit.Timelines;
using Dalamud.Interface.Textures.TextureWraps;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Data.Parsing.Uld;
using Lumina.Text.ReadOnly;

namespace AddonToolkit.Nodes;

public unsafe class ButtonNode : ButtonBase
{
    private readonly NineGridNode selectedBackgroundNode;

    private ButtonStyle buttonStyle = ButtonStyle.ButtonA;
    private Vector2?    contentPadding;
    private bool        showBackground = true;
    private bool        isComponentInitialized;

    public ButtonNode()
    {
        BackgroundNode = new NineGridNode();
        BackgroundNode.AttachNode(this);

        selectedBackgroundNode = new NineGridNode
        {
            IsVisible = false
        };
        selectedBackgroundNode.AttachNode(this);

        ImageNode = new ImageNode
        {
            WrapMode  = WrapMode.Stretch,
            IsVisible = false
        };
        ImageNode.AttachNode(this);

        LabelNode = new TextNode
        {
            AlignmentType = AlignmentType.Center,
            Role          = UITextRole.Button
        };
        LabelNode.AttachNode(this);

        ApplyStyle();

        Data->Nodes[0] = LabelNode.NodeId;
        Data->Nodes[1] = BackgroundNode.NodeId;

        InitializeComponentEvents();
        isComponentInitialized = true;
    }

    public NineGridNode BackgroundNode { get; }

    public TextNode LabelNode { get; }

    public ImageNode ImageNode { get; }

    public ButtonStyle ButtonStyle
    {
        get => buttonStyle;
        set
        {
            if (buttonStyle == value)
                return;

            buttonStyle = value;
            ApplyStyle();
            UpdateContentLayout();
        }
    }

    public ButtonTextureType TextureType
    {
        get => buttonStyle == ButtonStyle.ButtonB ?
                   ButtonTextureType.ButtonB :
                   ButtonTextureType.ButtonA;
        set => ButtonStyle = value == ButtonTextureType.ButtonB ?
                                 ButtonStyle.ButtonB :
                                 ButtonStyle.ButtonA;
    }

    public bool ShowBackground
    {
        get => showBackground;
        set
        {
            if (showBackground == value)
                return;

            showBackground = value;
            BackgroundNode.IsVisible = value &&
                                       buttonStyle != ButtonStyle.None;
        }
    }

    public Vector2? ContentPadding
    {
        get => contentPadding;
        set
        {
            if (contentPadding == value)
                return;

            contentPadding = value;
            UpdateContentLayout();
            ApplyForegroundTimeline();
        }
    }

    public bool Selected
    {
        get => Component->IsChecked;
        set => Component->SetChecked(value);
    }

    public ReadOnlySeString String
    {
        get => LabelNode.String;
        set
        {
            LabelNode.String    = value;
            LabelNode.IsVisible = !value.IsEmpty;
        }
    }

    public uint TextId
    {
        get => LabelNode.TextId;
        set
        {
            LabelNode.TextId    = value;
            LabelNode.IsVisible = value != 0;
        }
    }

    public NodeData.SheetType SheetType
    {
        get => LabelNode.SheetType;
        set => LabelNode.SheetType = value;
    }

    public uint IconId
    {
        get => ImageNode.IconId;
        set
        {
            ImageNode.ImageNodeFlags |= ImageNodeFlags.AutoFit;
            ImageNode.WrapMode       =  WrapMode.Stretch;
            ImageNode.IconId         =  value;
            ImageNode.IsVisible      =  value != 0;
            UpdateContentLayout();
        }
    }

    public string TexturePath
    {
        get => ImageNode.TexturePath;
        set
        {
            ImageNode.ImageNodeFlags &= ~ImageNodeFlags.AutoFit;
            ImageNode.WrapMode       =  WrapMode.Stretch;
            ImageNode.TexturePath    =  value;
            ImageNode.IsVisible      =  !string.IsNullOrEmpty(value);
            UpdateContentLayout();
        }
    }

    public Vector2 TextureCoordinates
    {
        get => ImageNode.TextureCoordinates;
        set
        {
            ImageNode.ImageNodeFlags     &= ~ImageNodeFlags.AutoFit;
            ImageNode.TextureCoordinates =  value;
        }
    }

    public Vector2 TextureSize
    {
        get => ImageNode.TextureSize;
        set
        {
            ImageNode.ImageNodeFlags &= ~ImageNodeFlags.AutoFit;
            ImageNode.TextureSize    =  value;
        }
    }

    public CircleButtonIcon? CircleIcon
    {
        get;
        set
        {
            field = value;

            if (value is not { } icon)
            {
                ApplyForegroundTimeline();
                return;
            }

            NodePresets.ApplyCircleIcon(ImageNode, icon);
            ImageNode.IsVisible = true;
            if (buttonStyle == ButtonStyle.ButtonA)
                ButtonStyle = ButtonStyle.None;
            else
                ApplyForegroundTimeline();
            UpdateContentLayout();
        }
    }

    public CameraSettingsButtonIcon? CameraSettingsIcon
    {
        get;
        set
        {
            field = value;
            if (value is not { } icon)
                return;

            NodePresets.ApplyCameraSettingsIcon(ImageNode, icon);
            ImageNode.IsVisible = true;
            if (buttonStyle == ButtonStyle.ButtonA)
                ButtonStyle = ButtonStyle.None;
            UpdateContentLayout();
        }
    }

    public override Vector2 PreferredSize =>
        buttonStyle == ButtonStyle.None ?
            ImageNode.TextureSize != Vector2.Zero ?
                ImageNode.TextureSize :
                new Vector2(28.0f, 28.0f) :
            ResolvedStyle.GetButtonSpec(buttonStyle).DefaultSize;

    public void LoadTexture(IDalamudTextureWrap texture)
    {
        ImageNode.ImageNodeFlags |= ImageNodeFlags.AutoFit;
        ImageNode.WrapMode       =  WrapMode.Stretch;
        ImageNode.LoadTexture(texture);
        ImageNode.IsVisible = true;
        UpdateContentLayout();
    }

    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();
        UpdateContentLayout();
    }

    protected override void OnStyleChanged(UIStyle style)
    {
        base.OnStyleChanged(style);
        ApplyStyle();
        UpdateContentLayout();
    }

    private void ApplyStyle()
    {
        var isListItem = buttonStyle == ButtonStyle.ListItem;
        var uiStyle    = ResolvedStyle;

        BackgroundNode.ClearTimeline();
        selectedBackgroundNode.ClearTimeline();
        ImageNode.ClearTimeline();
        LabelNode.ClearTimeline();

        selectedBackgroundNode.IsVisible = isListItem;
        BackgroundNode.IsVisible = showBackground &&
                                   buttonStyle != ButtonStyle.None;
        BackgroundNode.Alpha = isListItem ?
                                   0.0f :
                                   1.0f;

        uiStyle.ListItem.SelectedBackground.ApplyTo(selectedBackgroundNode);

        var foregroundOffset  = GetForegroundOffset(GetContentPadding());
        var imageBaseAddColor = GetImageBaseAddColor();

        switch (buttonStyle)
        {
            case ButtonStyle.None:
                LoadTwoPartTimelines(this, ImageNode, foregroundOffset, imageBaseAddColor);
                LoadTwoPartForegroundTimeline(LabelNode, foregroundOffset);
                break;

            case ButtonStyle.IconFrame:
                uiStyle.GetButtonSpec(ButtonStyle.IconFrame).Background.ApplyTo(BackgroundNode);
                LoadThreePartTimelines(this, BackgroundNode, ImageNode, foregroundOffset, imageBaseAddColor);
                break;

            case ButtonStyle.ListItem:
            {
                var spec = uiStyle.GetButtonSpec(ButtonStyle.ListItem);
                spec.Background.ApplyTo(BackgroundNode);
                ImageNode.AddColor      = imageBaseAddColor / 255.0f;
                LabelNode.Role          = spec.TextRole;
                LabelNode.AlignmentType = AlignmentType.Left;
                LabelNode.AddTextFlags(TextFlags.Ellipsis);
                LoadListItemTimelines();
                break;
            }

            default:
            {
                var spec = uiStyle.GetButtonSpec(buttonStyle);
                spec.Background.ApplyTo(BackgroundNode);
                ImageNode.AddColor      = imageBaseAddColor / 255.0f;
                LabelNode.Role          = spec.TextRole;
                LabelNode.AlignmentType = AlignmentType.Center;
                LoadThreePartTimelines(this, BackgroundNode, LabelNode, foregroundOffset);
                break;
            }
        }

        if (isComponentInitialized)
            SyncTimelineState();
    }

    private void ApplyForegroundTimeline()
    {
        var imageBaseAddColor = GetImageBaseAddColor();

        if (buttonStyle == ButtonStyle.ListItem)
        {
            ImageNode.AddColor = imageBaseAddColor / 255.0f;
            return;
        }

        var foregroundOffset = GetForegroundOffset(GetContentPadding());

        switch (buttonStyle)
        {
            case ButtonStyle.IconFrame:
                LoadThreePartForegroundTimeline(ImageNode, foregroundOffset, imageBaseAddColor);
                break;

            case ButtonStyle.None:
                LoadTwoPartForegroundTimeline(ImageNode, foregroundOffset, imageBaseAddColor);
                LoadTwoPartForegroundTimeline(LabelNode, foregroundOffset);
                break;

            default:
                ImageNode.AddColor = imageBaseAddColor / 255.0f;
                LoadThreePartForegroundTimeline(LabelNode, foregroundOffset);
                break;
        }

        if (isComponentInitialized)
            SyncTimelineState();
    }

    private Vector3 GetImageBaseAddColor() =>
        CircleIcon is not null ?
            ResolvedStyle.CircleIconAddColor :
            Vector3.Zero;

    private void SyncTimelineState()
    {
        var isCheckedListItem = buttonStyle == ButtonStyle.ListItem &&
                                Selected;
        var labelId = (IsEnabled, isCheckedListItem) switch
        {
            (true, true)   => 8,
            (true, false)  => 1,
            (false, true)  => 14,
            (false, false) => 7
        };

        Timeline?.PlayAnimation(AtkTimelineJumpBehavior.Initialize, labelId, true);
    }

    private Vector2 GetContentPadding() =>
        contentPadding ??
        (buttonStyle == ButtonStyle.None ?
             Vector2.Zero :
             ResolvedStyle.GetButtonSpec(buttonStyle).ContentPadding);

    private Vector2 GetForegroundOffset(Vector2 padding) =>
        contentPadding is not null ||
        buttonStyle == ButtonStyle.None ?
            padding :
            ResolvedStyle.GetButtonSpec(buttonStyle).ForegroundOffset;

    private void UpdateContentLayout()
    {
        BackgroundNode.Size         = Size;
        selectedBackgroundNode.Size = Size;

        var padding = GetContentPadding();

        if (buttonStyle == ButtonStyle.ListItem)
        {
            LabelNode.Position = padding;
            LabelNode.Size     = Vector2.Max(Vector2.Zero, new Vector2(Width - padding.X, Height - padding.Y));
            return;
        }

        var contentSize = Vector2.Max(Vector2.Zero, Size - (padding * 2.0f));
        LabelNode.Position = GetForegroundOffset(padding);
        LabelNode.Size     = contentSize;
        ImageNode.Position = padding;
        ImageNode.Size     = contentSize;
    }

    private void LoadListItemTimelines()
    {
        AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1, 120)
                .AddLabel(1,   1,  AtkTimelineJumpBehavior.Start,    0)
                .AddLabel(9,   0,  AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(10,  2,  AtkTimelineJumpBehavior.Start,    0)
                .AddLabel(19,  0,  AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(20,  3,  AtkTimelineJumpBehavior.Start,    0)
                .AddLabel(29,  0,  AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(30,  7,  AtkTimelineJumpBehavior.Start,    0)
                .AddLabel(39,  0,  AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(40,  6,  AtkTimelineJumpBehavior.Start,    0)
                .AddLabel(49,  0,  AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(50,  4,  AtkTimelineJumpBehavior.Start,    0)
                .AddLabel(59,  0,  AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(60,  8,  AtkTimelineJumpBehavior.Start,    0)
                .AddLabel(69,  0,  AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(70,  9,  AtkTimelineJumpBehavior.Start,    0)
                .AddLabel(79,  0,  AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(80,  10, AtkTimelineJumpBehavior.Start,    0)
                .AddLabel(89,  0,  AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(90,  14, AtkTimelineJumpBehavior.Start,    0)
                .AddLabel(99,  0,  AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(100, 13, AtkTimelineJumpBehavior.Start,    0)
                .AddLabel(109, 0,  AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(110, 11, AtkTimelineJumpBehavior.Start,    0)
                .AddLabel(120, 0,  AtkTimelineJumpBehavior.PlayOnce, 0)
                .EndFrameSet()
                .Build()
        );

        BackgroundNode.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1, 9)
                .AddFrame(1, alpha: 0)
                .EndFrameSet()
                .BeginFrameSet(10, 19)
                .AddFrame(10, alpha: 0)
                .AddFrame(13, alpha: 255)
                .EndFrameSet()
                .BeginFrameSet(20, 29)
                .AddFrame(20, alpha: 255)
                .EndFrameSet()
                .BeginFrameSet(40, 49)
                .AddFrame(40, alpha: 255)
                .EndFrameSet()
                .BeginFrameSet(50, 59)
                .AddFrame(50, alpha: 255)
                .AddFrame(52, alpha: 0)
                .EndFrameSet()
                .Build()
        );

        selectedBackgroundNode.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(60, 69)
                .AddFrame(60, alpha: 214, addColor: Vector3.Zero, multiplyColor: new Vector3(100.0f))
                .EndFrameSet()
                .BeginFrameSet(70, 79)
                .AddFrame(70, alpha: 214, addColor: Vector3.Zero, multiplyColor: new Vector3(100.0f))
                .AddFrame(72, alpha: 255, addColor: Vector3.Zero, multiplyColor: new Vector3(100.0f))
                .EndFrameSet()
                .BeginFrameSet(80, 89)
                .AddFrame(80, alpha: 255, addColor: Vector3.Zero, multiplyColor: new Vector3(100.0f))
                .EndFrameSet()
                .BeginFrameSet(90, 99)
                .AddFrame(90, alpha: 178, addColor: Vector3.Zero, multiplyColor: new Vector3(50.0f))
                .EndFrameSet()
                .BeginFrameSet(100, 109)
                .AddFrame(100, alpha: 255, addColor: Vector3.Zero, multiplyColor: new Vector3(100.0f))
                .EndFrameSet()
                .BeginFrameSet(110, 120)
                .AddFrame(110, alpha: 255, addColor: Vector3.Zero, multiplyColor: new Vector3(100.0f))
                .AddFrame(112, alpha: 214, addColor: Vector3.Zero, multiplyColor: new Vector3(100.0f))
                .EndFrameSet()
                .Build()
        );

        LabelNode.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1,   9).AddFrame(1, alpha: 255).EndFrameSet()
                .BeginFrameSet(10,  19).AddFrame(10, alpha: 255).EndFrameSet()
                .BeginFrameSet(20,  29).AddFrame(20, alpha: 255).EndFrameSet()
                .BeginFrameSet(30,  39).AddFrame(30, alpha: 127).EndFrameSet()
                .BeginFrameSet(40,  49).AddFrame(40, alpha: 255).EndFrameSet()
                .BeginFrameSet(50,  59).AddFrame(50, alpha: 255).EndFrameSet()
                .BeginFrameSet(60,  69).AddFrame(60, alpha: 255).EndFrameSet()
                .BeginFrameSet(70,  79).AddFrame(70, alpha: 255).EndFrameSet()
                .BeginFrameSet(80,  89).AddFrame(80, alpha: 255).EndFrameSet()
                .BeginFrameSet(90,  99).AddFrame(90, alpha: 127).EndFrameSet()
                .BeginFrameSet(100, 109).AddFrame(100, alpha: 255).EndFrameSet()
                .BeginFrameSet(110, 120).AddFrame(110, alpha: 255).EndFrameSet()
                .Build()
        );
    }
}
