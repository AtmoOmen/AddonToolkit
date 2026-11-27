using System.Numerics;
using AddonToolkit.BaseTypes.ComponentNode;
using AddonToolkit.Classes;
using AddonToolkit.Enums;
using AddonToolkit.Timelines;
using Dalamud.Game.Addon.Events;
using Dalamud.Interface;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Excel.Sheets;
using Lumina.Text.ReadOnly;
using OmenTools.Interop.Game.Lumina;

namespace AddonToolkit.Nodes;

public unsafe class IconNode : ComponentNode<AtkComponentIcon, AtkUldComponentDataIcon>
{
    private readonly ResNode   extrasContainer;
    private readonly ImageNode timelineImageNode;
    private readonly ResNode   cooldownContainer;
    private readonly ImageNode glossyImageFrame;
    private readonly ImageNode cooldownImage;
    private readonly ResNode   alternateCooldownContainer;
    private readonly ImageNode alternateCooldownImage;
    private readonly ResNode   antsContainer;
    private readonly ImageNode antsImageNode;
    private readonly ImageNode hoveredBorderImageNode;
    private readonly ImageNode chargeCountImageNode;
    private readonly TextNode  resourceCostTextNode;
    private readonly TextNode  cooldownTextNode;
    private readonly ImageNode clickFlashImageNode;
    private readonly ResNode   indicator1Container;
    private readonly ImageNode indicator1Image;
    private readonly ResNode   indicator2Container;
    private readonly ImageNode indicator2Image;

    private bool clickEventsRegistered;

    public IconNode()
    {
        SetInternalComponentType(ComponentType.Icon);

        IconImage = new ImageNode
        {
            NodeId         = 20,
            Size           = new Vector2(ICON_IMAGE_SIZE),
            Position       = Vector2.Zero,
            TextureSize    = new Vector2(32.0f, 32.0f),
            WrapMode       = WrapMode.Tile,
            ImageNodeFlags = ImageNodeFlags.AutoFit
        };
        IconImage.AttachNode(this);

        extrasContainer = new ResNode
        {
            NodeId   = 6,
            Size     = new Vector2(60.0f, 60.0f),
            Position = new Vector2(-2.0f, 0.0f)
        };
        extrasContainer.AttachNode(this);

        timelineImageNode = new ImageNode
        {
            NodeId         = 19,
            Size           = new Vector2(40.0f, 40.0f),
            Position       = new Vector2(4.0f,  4.0f),
            NodeFlags      = NodeFlags.Enabled | NodeFlags.EmitsEvents,
            WrapMode       = WrapMode.Tile,
            ImageNodeFlags = ImageNodeFlags.AutoFit
        };
        timelineImageNode.AttachNode(extrasContainer);

        cooldownContainer = new ResNode
        {
            NodeId    = 16,
            Size      = new Vector2(48.0f, 48.0f),
            NodeFlags = NodeFlags.Enabled | NodeFlags.EmitsEvents
        };
        cooldownContainer.AttachNode(extrasContainer);

        glossyImageFrame = new ImageNode
        {
            NodeId    = 18,
            Size      = new Vector2(48.0f, 48.0f),
            NodeFlags = NodeFlags.Visible | NodeFlags.Enabled | NodeFlags.EmitsEvents,
            WrapMode  = WrapMode.Tile
        };
        IconNodeTextureHelper.LoadIconAFrameTexture(glossyImageFrame);
        glossyImageFrame.AttachNode(cooldownContainer);

        cooldownImage = new ImageNode
        {
            NodeId    = 17,
            Size      = new Vector2(44.0f, 46.0f),
            Position  = new Vector2(2.0f,  2.0f),
            NodeFlags = NodeFlags.Visible | NodeFlags.Enabled | NodeFlags.EmitsEvents,
            WrapMode  = WrapMode.Tile,
            PartId    = 80
        };
        IconNodeTextureHelper.LoadIconARecastTexture(cooldownImage);
        cooldownImage.AttachNode(cooldownContainer);

        alternateCooldownContainer = new ResNode
        {
            NodeId    = 14,
            Size      = new Vector2(44.0f, 48.0f),
            Position  = new Vector2(2.0f,  0.0f),
            NodeFlags = NodeFlags.Enabled | NodeFlags.EmitsEvents
        };
        alternateCooldownContainer.AttachNode(extrasContainer);

        alternateCooldownImage = new ImageNode
        {
            NodeId    = 15,
            Size      = new Vector2(44.0f, 46.0f),
            Position  = new Vector2(0.0f,  2.0f),
            Origin    = new Vector2(22.0f, 23.0f),
            NodeFlags = NodeFlags.Visible | NodeFlags.Enabled | NodeFlags.EmitsEvents,
            WrapMode  = WrapMode.Tile,
            PartId    = 80
        };
        IconNodeTextureHelper.LoadIconARecast2Texture(alternateCooldownImage);
        alternateCooldownImage.AttachNode(alternateCooldownContainer);

        antsContainer = new ResNode
        {
            NodeId    = 12,
            Size      = new Vector2(48.0f, 48.0f),
            NodeFlags = NodeFlags.Enabled | NodeFlags.EmitsEvents
        };
        antsContainer.AttachNode(extrasContainer);

        antsImageNode = new ImageNode
        {
            NodeId    = 13,
            Size      = new Vector2(48.0f, 48.0f),
            NodeFlags = NodeFlags.Visible | NodeFlags.Enabled | NodeFlags.EmitsEvents,
            WrapMode  = WrapMode.Tile,
            PartId    = 13
        };
        IconNodeTextureHelper.LoadIconAFrameTexture(antsImageNode);
        antsImageNode.AttachNode(antsContainer);

        hoveredBorderImageNode = new ImageNode
        {
            NodeId    = 11,
            Size      = new Vector2(72.0f,  72.0f),
            Position  = new Vector2(-12.0f, -12.0f),
            NodeFlags = NodeFlags.Visible | NodeFlags.Enabled | NodeFlags.EmitsEvents,
            PartId    = 16,
            WrapMode  = WrapMode.Tile
        };
        IconNodeTextureHelper.LoadIconAFrameTexture(hoveredBorderImageNode);
        hoveredBorderImageNode.AttachNode(extrasContainer);

        chargeCountImageNode = new ImageNode
        {
            NodeId    = 10,
            Size      = new Vector2(20.0f, 20.0f),
            Position  = new Vector2(28.0f, 28.0f),
            NodeFlags = NodeFlags.Enabled | NodeFlags.EmitsEvents,
            WrapMode  = WrapMode.Tile
        };

        for (var yIndex = 0; yIndex < 2; yIndex++)
        {
            for (var xIndex = 0; xIndex < 5; xIndex++)
            {
                chargeCountImageNode.AddPart
                (
                    new Part
                    {
                        TexturePath        = CHARGE_ICON_TEXTURE,
                        TextureCoordinates = new Vector2(xIndex * 20.0f, yIndex * 20.0f),
                        Size               = new Vector2(20.0f,          20.0f),
                        Id                 = (uint)(xIndex + yIndex)
                    }
                );
            }
        }

        chargeCountImageNode.AttachNode(extrasContainer);

        QuantityTextNode = new TextNode
        {
            NodeId             = 9,
            Size               = new Vector2(40.0f, 12.0f),
            Position           = new Vector2(4.0f,  34.0f),
            NodeFlags          = NodeFlags.Enabled | NodeFlags.EmitsEvents,
            ColorID            = 50,
            TextOutlineColorID = 51,
            AlignmentType      = AlignmentType.Right
        };
        QuantityTextNode.AttachNode(extrasContainer);

        resourceCostTextNode = new TextNode
        {
            NodeId           = 8,
            Size             = new Vector2(48.0f, 12.0f),
            Position         = new Vector2(3.0f,  37.0f),
            NodeFlags        = NodeFlags.Enabled | NodeFlags.EmitsEvents,
            Color            = CostTextColor.Mana.TextColor,
            TextOutlineColor = CostTextColor.Mana.TextOutlineColor,
            AlignmentType    = AlignmentType.Left,
            FontType         = FontType.Axis,
            FontSize         = 12,
            TextFlags        = TextFlags.Edge
        };
        resourceCostTextNode.AttachNode(extrasContainer);

        cooldownTextNode = new TextNode
        {
            NodeId           = 22,
            Size             = new Vector2(40.0f, 35.0f),
            Position         = new Vector2(4.0f,  7.0f),
            NodeFlags        = NodeFlags.Enabled | NodeFlags.EmitsEvents,
            TextColor        = KnownColor.White.Vector(),
            TextOutlineColor = KnownColor.Black.Vector(),
            AlignmentType    = AlignmentType.Center,
            TextFlags        = TextFlags.Edge,
            FontSize         = 24,
            FontType         = FontType.TrumpGothic
        };
        cooldownTextNode.AttachNode(extrasContainer);

        clickFlashImageNode = new ImageNode
        {
            NodeId    = 7,
            Size      = new Vector2(64.0f, 64.0f),
            Position  = new Vector2(-8.0f, -8.0f),
            Origin    = new Vector2(32.0f, 32.0f),
            NodeFlags = NodeFlags.Enabled | NodeFlags.EmitsEvents,
            WrapMode  = WrapMode.Tile,
            PartId    = 17
        };
        IconNodeTextureHelper.LoadIconAFrameTexture(clickFlashImageNode);
        clickFlashImageNode.AttachNode(extrasContainer);

        indicator1Container = new ResNode
        {
            NodeId   = 4,
            Size     = new Vector2(18.0f, 18.0f),
            Position = new Vector2(27.0f, 11.0f)
        };
        indicator1Container.AttachNode(this);

        indicator1Image = CreateIndicatorImage(5, 25);
        indicator1Image.AttachNode(indicator1Container);

        indicator2Container = new ResNode
        {
            NodeId   = 2,
            Size     = new Vector2(18.0f, 18.0f),
            Position = new Vector2(27.0f, -2.0f)
        };
        indicator2Container.AttachNode(this);

        indicator2Image = CreateIndicatorImage(3, 30);
        indicator2Image.AttachNode(indicator2Container);

        BuildTimelines();

        Data->Nodes[0] = IconImage.NodeId;
        Data->Nodes[1] = cooldownContainer.NodeId;
        Data->Nodes[2] = extrasContainer.NodeId;
        Data->Nodes[3] = resourceCostTextNode.NodeId;
        Data->Nodes[4] = QuantityTextNode.NodeId;
        Data->Nodes[5] = antsContainer.NodeId;
        Data->Nodes[6] = indicator1Image.NodeId;
        Data->Nodes[7] = indicator2Image.NodeId;

        InitializeComponentEvents();

        Size = new Vector2(ICON_IMAGE_SIZE);
    }

    public ImageNode IconImage { get; }

    public TextNode QuantityTextNode { get; }

    public uint IconId
    {
        get => Component->IconId;
        set => Component->LoadIcon(value);
    }

    public uint ItemID
    {
        get;
        set
        {
            if (field == value)
                return;

            if (!LuminaGetter.TryGetRow(value, out Item row))
                return;

            field       = value;
            IconId      = row.Icon;
            ItemTooltip = row.RowId;
        }
    }

    public AtkEventListener.Delegates.ReceiveEvent? OnClick
    {
        get;
        set
        {
            field = value;

            if (value is not null &&
                !clickEventsRegistered)
            {
                clickEventsRegistered = true;
                AddNodeFlags(NodeFlags.HasCollision);
                AddEvent(AtkEventType.MouseOver,  () => IAddonEventManager.Instance().SetCursor(AddonCursorType.Clickable));
                AddEvent(AtkEventType.MouseOut,   () => IAddonEventManager.Instance().ResetCursor());
                AddEvent(AtkEventType.MouseClick, MouseClickHandler);
            }
        }
    }

    public bool IsIconLoading => Component->Flags.HasFlag(IconComponentFlags.IsIconLoading);

    public bool IsIconDisabled
    {
        get => Component->Flags.HasFlag(IconComponentFlags.IsDisabled);
        set => Component->SetIconImageDisableState(value);
    }

    public byte ComboLevel
    {
        get
        {
            if (Component->Flags.HasFlag(IconComponentFlags.ComboLevel3))
                return 3;

            if (Component->Flags.HasFlag(IconComponentFlags.ComboLevel2))
                return 2;

            return Component->Flags.HasFlag(IconComponentFlags.ComboLevel1) ?
                       (byte)1 :
                       (byte)0;
        }
        set => Component->SetComboLevel(value is >= 1 and <= 3, (byte)(value - 1));
    }

    public bool IsMacro
    {
        get => Component->Flags.HasFlag(IconComponentFlags.IsMacro);
        set => Component->SetIsMacro(value);
    }

    public bool IsRecipe
    {
        get => Component->Flags.HasFlag(IconComponentFlags.IsRecipe);
        set => Component->SetIsRecipe(value);
    }

    public bool IsBeingDragged => Component->Flags.HasFlag(IconComponentFlags.IsBeingDragged);

    public ReadOnlySeString ResourceCostString
    {
        get => resourceCostTextNode.String;
        set => resourceCostTextNode.String = value;
    }

    public uint ResourceCostValue
    {
        get;
        set
        {
            field              = value;
            ResourceCostString = value.ToString();
        }
    }

    public bool ResourceCostVisible
    {
        get => resourceCostTextNode.IsVisible;
        set => resourceCostTextNode.IsVisible = value;
    }

    public int ChargeCount
    {
        get => (int)chargeCountImageNode.PartId;
        set => chargeCountImageNode.PartId = (uint)value;
    }

    public bool ChargeCountVisible
    {
        get;
        set
        {
            field                                = value;
            chargeCountImageNode.IsVisible       = value;
            alternateCooldownContainer.IsVisible = value;
        }
    }

    public float ChargePercent
    {
        get => alternateCooldownImage.PartId;
        set => alternateCooldownImage.PartId = (uint)((value * 80.0f) + 81.0f);
    }

    public ReadOnlySeString CooldownSecondsString
    {
        get => cooldownTextNode.String;
        set => cooldownTextNode.String = value;
    }

    public uint CooldownSeconds
    {
        get;
        set
        {
            field                 = value;
            CooldownSecondsString = value.ToString();
        }
    }

    public bool CooldownSecondsVisible
    {
        get => cooldownTextNode.IsVisible;
        set => cooldownTextNode.IsVisible = value;
    }

    public float CooldownPercent
    {
        get => cooldownImage.PartId;
        set => cooldownImage.PartId = (uint)(value * 80.0f);
    }

    public bool CooldownPercentVisible
    {
        get;
        set
        {
            field                      = value;
            glossyImageFrame.IsVisible = !value;
            cooldownImage.IsVisible    = value;
        }
    }

    public CostTextColor CostTextColor
    {
        get;
        set
        {
            field                                 = value;
            resourceCostTextNode.TextColor        = value.TextColor;
            resourceCostTextNode.TextOutlineColor = value.TextOutlineColor;
        }
    } = CostTextColor.Mana;

    public bool IsInvalid
    {
        get;
        set
        {
            field = value;

            if (value)
            {
                CostTextColor              = CostTextColor.Error;
                cooldownContainer.AddColor = new Vector3(0.188f, -0.188f, -0.188f);
            }
            else
                cooldownContainer.AddColor = Vector3.Zero;
        }
    }

    public bool ShowMacroIcon
    {
        get;
        set
        {
            field = value;

            if (value)
                indicator2Image.PartId = 14;

            indicator2Image.IsVisible = value;
        }
    }

    public bool IsFaded
    {
        get;
        set
        {
            field = value;
            var tint = value ?
                           new Vector3(0.5f) :
                           Vector3.One;
            IconImage.MultiplyColor            = tint;
            resourceCostTextNode.MultiplyColor = tint;
        }
    }

    public bool IsAnts
    {
        get => antsContainer.Timeline?.ActiveLabelId is 26;
        set
        {
            antsContainer.Timeline?.PlayAnimation
            (
                value ?
                    26 :
                    0
            );
            antsContainer.IsVisible = value;
        }
    }

    public override Vector2 PreferredSize => new(ICON_IMAGE_SIZE);

    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();

        var scale = Size / ICON_IMAGE_SIZE;

        IconImage.Scale = scale;

        extrasContainer.Scale    = scale;
        extrasContainer.Position = new Vector2(-4.0f, -3.0f) * scale;

        indicator1Container.Scale    = scale;
        indicator1Container.Position = new Vector2(25.0f, 8.0f) * scale;

        indicator2Container.Scale    = scale;
        indicator2Container.Position = new Vector2(25.0f, -5.0f) * scale;
    }

    private void MouseClickHandler
    (
        AtkEventListener* thisPtr,
        AtkEventType      eventType,
        int               eventParam,
        AtkEvent*         atkEvent,
        AtkEventData*     atkEventData
    ) =>
        OnClick?.Invoke(thisPtr, eventType, eventParam, atkEvent, atkEventData);

    private static ImageNode CreateIndicatorImage(uint nodeId, uint partId)
    {
        var image = new ImageNode
        {
            NodeId    = nodeId,
            Size      = new Vector2(18.0f, 18.0f),
            NodeFlags = NodeFlags.Visible | NodeFlags.Enabled | NodeFlags.EmitsEvents,
            WrapMode  = WrapMode.Stretch,
            PartId    = partId
        };
        IconNodeTextureHelper.LoadIconAFrameTexture(image);
        image.AddTimeline
        (
            new TimelineBuilder()
                .AddFrameSetWithFrame(11,  20,  11,  partId: 14)
                .AddFrameSetWithFrame(21,  30,  21,  partId: 15)
                .AddFrameSetWithFrame(31,  40,  31,  partId: 21)
                .AddFrameSetWithFrame(41,  50,  41,  partId: 22)
                .AddFrameSetWithFrame(51,  60,  51,  partId: 23)
                .AddFrameSetWithFrame(61,  70,  61,  partId: 24)
                .AddFrameSetWithFrame(71,  79,  71,  partId: 29)
                .AddFrameSetWithFrame(80,  89,  80,  partId: 30)
                .AddFrameSetWithFrame(90,  99,  90,  partId: 25)
                .AddFrameSetWithFrame(100, 109, 100, partId: 26)
                .AddFrameSetWithFrame(110, 119, 110, partId: 27)
                .AddFrameSetWithFrame(120, 129, 120, partId: 28)
                .Build()
        );
        return image;
    }

    private void BuildTimelines()
    {
        extrasContainer.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1, 59)
                .AddLabelPair(1,  9,  1)
                .AddLabelPair(10, 19, 2)
                .AddLabelPair(20, 29, 3)
                .AddLabelPair(30, 39, 7)
                .AddLabelPair(40, 49, 6)
                .AddLabelPair(50, 59, 4)
                .EndFrameSet()
                .Build()
        );

        var iconIndicatorTimeline = new TimelineBuilder()
                                    .BeginFrameSet(1, 129)
                                    .AddLabel(1,   17,  AtkTimelineJumpBehavior.PlayOnce, 0)
                                    .AddLabel(11,  101, AtkTimelineJumpBehavior.PlayOnce, 0)
                                    .AddLabel(21,  102, AtkTimelineJumpBehavior.PlayOnce, 0)
                                    .AddLabel(31,  103, AtkTimelineJumpBehavior.PlayOnce, 0)
                                    .AddLabel(41,  104, AtkTimelineJumpBehavior.PlayOnce, 0)
                                    .AddLabel(51,  105, AtkTimelineJumpBehavior.PlayOnce, 0)
                                    .AddLabel(61,  106, AtkTimelineJumpBehavior.PlayOnce, 0)
                                    .AddLabel(71,  107, AtkTimelineJumpBehavior.PlayOnce, 0)
                                    .AddLabel(80,  108, AtkTimelineJumpBehavior.PlayOnce, 0)
                                    .AddLabel(90,  109, AtkTimelineJumpBehavior.PlayOnce, 0)
                                    .AddLabel(100, 110, AtkTimelineJumpBehavior.PlayOnce, 0)
                                    .AddLabel(110, 111, AtkTimelineJumpBehavior.PlayOnce, 0)
                                    .AddLabel(120, 112, AtkTimelineJumpBehavior.PlayOnce, 0)
                                    .EndFrameSet();

        indicator1Container.AddTimeline(iconIndicatorTimeline.Build());
        indicator2Container.AddTimeline(iconIndicatorTimeline.Build());

        timelineImageNode.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(10, 19)
                .AddFrame(10, alpha: 0,  multiplyColor: new Vector3(100.0f), addColor: new Vector3(255.0f))
                .AddFrame(12, alpha: 63, multiplyColor: new Vector3(100.0f), addColor: new Vector3(255.0f))
                .EndFrameSet()
                .BeginFrameSet(20, 29)
                .AddFrame(20, alpha: 63, multiplyColor: new Vector3(100.0f), addColor: new Vector3(255.0f))
                .EndFrameSet()
                .BeginFrameSet(40, 49)
                .AddFrame(40, alpha: 63, multiplyColor: new Vector3(100.0f), addColor: new Vector3(255.0f))
                .EndFrameSet()
                .BeginFrameSet(50, 59)
                .AddFrame(50, alpha: 63, multiplyColor: new Vector3(100.0f), addColor: new Vector3(255.0f))
                .AddFrame(52, alpha: 0,  multiplyColor: new Vector3(100.0f), addColor: new Vector3(255.0f))
                .EndFrameSet()
                .Build()
        );

        cooldownContainer.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1, 165)
                .AddLabel(1,  19,  AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(11, 20,  AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(21, 21,  AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(31, 22,  AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(41, 101, AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabel(51, 102, AtkTimelineJumpBehavior.PlayOnce, 0)
                .AddLabelPair(61,  142, 24)
                .AddLabelPair(143, 165, 25)
                .EndFrameSet()
                .AddFrameSetWithFrame(1, 9, 1, multiplyColor: new Vector3(100.0f), addColor: Vector3.Zero)
                .BeginFrameSet(10, 19)
                .AddFrame(10, multiplyColor: new Vector3(100.0f), addColor: Vector3.Zero)
                .AddFrame(12, multiplyColor: new Vector3(100.0f), addColor: new Vector3(16.0f))
                .EndFrameSet()
                .AddFrameSetWithFrame(20, 29, 20, multiplyColor: new Vector3(100.0f), addColor: new Vector3(16.0f))
                .AddFrameSetWithFrame(30, 39, 30, multiplyColor: new Vector3(100.0f), addColor: Vector3.Zero)
                .AddFrameSetWithFrame(40, 49, 40, multiplyColor: new Vector3(100.0f), addColor: new Vector3(16.0f))
                .BeginFrameSet(50, 59)
                .AddFrame(50, multiplyColor: new Vector3(100.0f), addColor: new Vector3(16.0f))
                .AddFrame(52, multiplyColor: new Vector3(100.0f), addColor: Vector3.Zero)
                .EndFrameSet()
                .Build()
        );

        glossyImageFrame.AddTimeline
        (
            new TimelineBuilder()
                .AddFrameSetWithFrame(1,   10,  1,   partId: 0)
                .AddFrameSetWithFrame(11,  20,  11,  partId: 1)
                .AddFrameSetWithFrame(21,  30,  21,  partId: 2)
                .AddFrameSetWithFrame(31,  40,  31,  partId: 3)
                .AddFrameSetWithFrame(41,  50,  41,  partId: 18)
                .AddFrameSetWithFrame(51,  60,  51,  partId: 19)
                .AddFrameSetWithFrame(143, 165, 143, partId: 0)
                .Build()
        );

        cooldownImage.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(61, 142)
                .AddFrame(61,  alpha: 255, partId: 1)
                .AddFrame(142, alpha: 255, partId: 79)
                .EndFrameSet()
                .BeginFrameSet(143, 165)
                .AddFrame(143, alpha: 255, partId: 80)
                .AddFrame(165, alpha: 0,   partId: 79)
                .EndFrameSet()
                .Build()
        );

        alternateCooldownContainer.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1, 205)
                .AddLabel(1,   17,  AtkTimelineJumpBehavior.PlayOnce,    0)
                .AddLabel(11,  101, AtkTimelineJumpBehavior.Start,       0)
                .AddLabel(92,  0,   AtkTimelineJumpBehavior.PlayOnce,    0)
                .AddLabel(93,  102, AtkTimelineJumpBehavior.Start,       0)
                .AddLabel(174, 0,   AtkTimelineJumpBehavior.PlayOnce,    0)
                .AddLabel(175, 103, AtkTimelineJumpBehavior.Start,       0)
                .AddLabel(205, 0,   AtkTimelineJumpBehavior.LoopForever, 103)
                .EndFrameSet()
                .Build()
        );

        alternateCooldownImage.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(11, 92)
                .AddFrame(11, alpha: 255, scale: Vector2.One, multiplyColor: new Vector3(100.0f), addColor: Vector3.Zero, partId: 1)
                .AddFrame(92, alpha: 255, scale: Vector2.One, multiplyColor: new Vector3(100.0f), addColor: Vector3.Zero, partId: 79)
                .EndFrameSet()
                .BeginFrameSet(93, 174)
                .AddFrame(93,  alpha: 255, scale: Vector2.One, multiplyColor: new Vector3(100.0f), addColor: Vector3.Zero, partId: 82)
                .AddFrame(174, alpha: 255, scale: Vector2.One, multiplyColor: new Vector3(100.0f), addColor: Vector3.Zero, partId: 160)
                .EndFrameSet()
                .BeginFrameSet(175, 205)
                .AddFrame(175, alpha: 255, scale: Vector2.One,        multiplyColor: new Vector3(100.0f), addColor: Vector3.Zero,        partId: 80)
                .AddFrame(191, alpha: 255, scale: new Vector2(1.2f),  multiplyColor: new Vector3(100.0f), addColor: new Vector3(200.0f), partId: 80)
                .AddFrame(205, alpha: 0,   scale: new Vector2(1.25f), multiplyColor: new Vector3(100.0f), addColor: new Vector3(200.0f), partId: 80)
                .EndFrameSet()
                .Build()
        );

        antsContainer.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1, 9)
                .AddLabel(1, 0,  AtkTimelineJumpBehavior.PlayOnce,    0)
                .AddLabel(2, 26, AtkTimelineJumpBehavior.Start,       0)
                .AddLabel(9, 0,  AtkTimelineJumpBehavior.LoopForever, 26)
                .EndFrameSet()
                .Build()
        );

        antsImageNode.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(2, 9)
                .AddFrame(2, partId: 6)
                .AddFrame(9, partId: 13)
                .EndFrameSet()
                .Build()
        );

        hoveredBorderImageNode.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(10, 19)
                .AddFrame(10, alpha: 0,   multiplyColor: new Vector3(100.0f), addColor: Vector3.Zero)
                .AddFrame(12, alpha: 255, multiplyColor: new Vector3(100.0f), addColor: Vector3.Zero)
                .EndFrameSet()
                .BeginFrameSet(20, 29)
                .AddFrame(20, alpha: 255, multiplyColor: new Vector3(100.0f), addColor: Vector3.Zero)
                .EndFrameSet()
                .BeginFrameSet(40, 49)
                .AddFrame(40, alpha: 255, multiplyColor: new Vector3(100.0f), addColor: Vector3.Zero)
                .EndFrameSet()
                .BeginFrameSet(50, 59)
                .AddFrame(50, alpha: 255, multiplyColor: new Vector3(100.0f), addColor: Vector3.Zero)
                .AddFrame(52, alpha: 0,   multiplyColor: new Vector3(100.0f), addColor: Vector3.Zero)
                .EndFrameSet()
                .Build()
        );

        clickFlashImageNode.AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(20, 29)
                .AddFrame(20, alpha: 255, scale: new Vector2(0.1f))
                .AddFrame(29, alpha: 0,   scale: Vector2.One)
                .EndFrameSet()
                .Build()
        );
    }

    #region 常量

    private const float  ICON_IMAGE_SIZE     = 40.0f;
    private const string CHARGE_ICON_TEXTURE = "ui/uld/IconA_ChargeIcon.tex";

    #endregion
}
