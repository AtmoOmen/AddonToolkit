using System.Numerics;
using AddonToolkit.Enums;
using AddonToolkit.Presets;
using AddonToolkit.Timelines;
using Dalamud.Interface.Textures.TextureWraps;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Data.Parsing.Uld;
using Lumina.Text.ReadOnly;

namespace AddonToolkit.Nodes;

public unsafe class ButtonNode : ButtonBase
{
    private readonly NineGridNode selectedBackgroundNode;

    private ButtonStyle style = ButtonStyle.ButtonA;
    private Vector2?    contentPadding;
    private bool        showBackground = true;
    private bool        isComponentInitialized;

    public ButtonNode()
    {
        BackgroundNode = new NineGridNode();
        BackgroundNode.AttachNode(this);

        selectedBackgroundNode = new NineGridNode
        {
            TexturePath        = LIST_ITEM_TEXTURE,
            TextureCoordinates = new Vector2(0.0f,  0.0f),
            TextureSize        = new Vector2(64.0f, 22.0f),
            LeftOffset         = 16.0f,
            RightOffset        = 1.0f,
            IsVisible          = false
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
            TextColorID   = 50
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

    public ButtonStyle Style
    {
        get => style;
        set
        {
            if (style == value)
                return;

            style = value;
            ApplyStyle();
            UpdateContentLayout();
        }
    }

    public ButtonTextureType TextureType
    {
        get => style == ButtonStyle.ButtonB ?
                   ButtonTextureType.ButtonB :
                   ButtonTextureType.ButtonA;
        set => Style = value == ButtonTextureType.ButtonB ?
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
                                       style != ButtonStyle.None;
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
                return;

            NodePresets.ApplyCircleIcon(ImageNode, icon);
            ImageNode.IsVisible = true;
            if (style == ButtonStyle.ButtonA)
                Style = ButtonStyle.None;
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
            if (style == ButtonStyle.ButtonA)
                Style = ButtonStyle.None;
            UpdateContentLayout();
        }
    }

    public override Vector2 PreferredSize =>
        style switch
        {
            ButtonStyle.ButtonB   => new Vector2(100.0f, 36.0f),
            ButtonStyle.IconFrame => new Vector2(40.0f,  40.0f),
            ButtonStyle.ListItem  => new Vector2(160.0f, 22.0f),
            ButtonStyle.None => ImageNode.TextureSize != Vector2.Zero ?
                                    ImageNode.TextureSize :
                                    new Vector2(28.0f, 28.0f),
            _ => new Vector2(100.0f, 28.0f)
        };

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

    private void ApplyStyle()
    {
        var isListItem = style == ButtonStyle.ListItem;

        BackgroundNode.ClearTimeline();
        selectedBackgroundNode.ClearTimeline();
        ImageNode.ClearTimeline();
        LabelNode.ClearTimeline();

        selectedBackgroundNode.IsVisible = isListItem;
        BackgroundNode.IsVisible = showBackground &&
                                   style != ButtonStyle.None;
        BackgroundNode.Alpha = isListItem ?
                                   0.0f :
                                   1.0f;

        var foregroundOffset = GetForegroundOffset(GetContentPadding());

        switch (style)
        {
            case ButtonStyle.ButtonB:
                BackgroundNode.TexturePath        = BUTTON_B_TEXTURE;
                BackgroundNode.TextureCoordinates = Vector2.Zero;
                BackgroundNode.TextureSize        = new Vector2(80.0f, 36.0f);
                BackgroundNode.Offsets            = new Vector4(0.0f, 0.0f, 20.0f, 20.0f);
                LabelNode.AlignmentType           = AlignmentType.Center;
                LabelNode.TextColorID             = 50;
                LoadThreePartTimelines(this, BackgroundNode, LabelNode, foregroundOffset);
                break;

            case ButtonStyle.IconFrame:
                BackgroundNode.TexturePath        = BG_PARTS_TEXTURE;
                BackgroundNode.TextureCoordinates = new Vector2(33.0f, 65.0f);
                BackgroundNode.TextureSize        = new Vector2(32.0f, 32.0f);
                BackgroundNode.Offsets            = new Vector4(8.0f);
                LoadThreePartTimelines(this, BackgroundNode, ImageNode, foregroundOffset);
                break;

            case ButtonStyle.ListItem:
                BackgroundNode.TexturePath        = LIST_ITEM_TEXTURE;
                BackgroundNode.TextureCoordinates = new Vector2(0.0f,  22.0f);
                BackgroundNode.TextureSize        = new Vector2(64.0f, 22.0f);
                BackgroundNode.Offsets            = new Vector4(0.0f, 0.0f, 16.0f, 1.0f);
                LabelNode.AlignmentType           = AlignmentType.Left;
                LabelNode.TextColorID             = 8;
                LabelNode.TextOutlineColorID      = 7;
                LabelNode.FontType                = FontType.Axis;
                LabelNode.FontSize                = 14;
                LabelNode.TextFlags               = TextFlags.Ellipsis;
                LoadListItemTimelines();
                break;

            case ButtonStyle.None:
                LoadTwoPartTimelines(this, ImageNode, foregroundOffset);
                LoadTwoPartForegroundTimeline(LabelNode, foregroundOffset);
                break;

            default:
                BackgroundNode.TexturePath        = BUTTON_A_TEXTURE;
                BackgroundNode.TextureCoordinates = Vector2.Zero;
                BackgroundNode.TextureSize        = new Vector2(100.0f, 28.0f);
                BackgroundNode.Offsets            = new Vector4(0.0f, 0.0f, 16.0f, 16.0f);
                LabelNode.AlignmentType           = AlignmentType.Center;
                LabelNode.TextColorID             = 50;
                LoadThreePartTimelines(this, BackgroundNode, LabelNode, foregroundOffset);
                break;
        }

        if (isComponentInitialized)
            SyncTimelineState();
    }

    private void ApplyForegroundTimeline()
    {
        if (style == ButtonStyle.ListItem)
            return;

        var foregroundOffset = GetForegroundOffset(GetContentPadding());

        switch (style)
        {
            case ButtonStyle.IconFrame:
                LoadThreePartForegroundTimeline(ImageNode, foregroundOffset);
                break;

            case ButtonStyle.None:
                LoadTwoPartForegroundTimeline(ImageNode, foregroundOffset);
                LoadTwoPartForegroundTimeline(LabelNode, foregroundOffset);
                break;

            default:
                LoadThreePartForegroundTimeline(LabelNode, foregroundOffset);
                break;
        }

        if (isComponentInitialized)
            SyncTimelineState();
    }

    private void SyncTimelineState()
    {
        var isCheckedListItem = style == ButtonStyle.ListItem &&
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
        style switch
        {
            ButtonStyle.ButtonB   => new Vector2(16.0f, 6.0f),
            ButtonStyle.IconFrame => new Vector2(8.0f,  8.0f),
            ButtonStyle.ListItem  => new Vector2(10.0f, 1.0f),
            ButtonStyle.None      => Vector2.Zero,
            _                     => new Vector2(16.0f, 4.0f)
        };

    private Vector2 GetForegroundOffset(Vector2 padding) =>
        style == ButtonStyle.ButtonA ?
            padding with { Y = MathF.Max(0.0f, padding.Y - 1.0f) } :
            padding;

    private void UpdateContentLayout()
    {
        BackgroundNode.Size         = Size;
        selectedBackgroundNode.Size = Size;

        var padding = GetContentPadding();

        if (style == ButtonStyle.ListItem)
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

    #region 常量

    private const string BUTTON_A_TEXTURE  = "ui/uld/ButtonA.tex";
    private const string BUTTON_B_TEXTURE  = "ui/uld/ButtonB.tex";
    private const string BG_PARTS_TEXTURE  = "ui/uld/BgParts.tex";
    private const string LIST_ITEM_TEXTURE = "ui/uld/ListItemA.tex";

    #endregion
}
