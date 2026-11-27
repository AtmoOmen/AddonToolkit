using System.Numerics;
using AddonToolkit.BaseTypes.ComponentNode;
using AddonToolkit.Classes;
using AddonToolkit.Enums;
using AddonToolkit.Timelines;
using FFXIVClientStructs.FFXIV.Client.Enums;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Excel.Sheets;
using Lumina.Text;
using Lumina.Text.ReadOnly;
using OmenTools.Interop.Game.Lumina;

namespace AddonToolkit.Nodes;

public unsafe class DragDropNode : ComponentNode<AtkComponentDragDrop, AtkUldComponentDataDragDrop>
{
    public DragDropNode()
    {
        SetInternalComponentType(ComponentType.DragDrop);
        TooltipRegistered = true;

        DragDropBackgroundNode = new ImageNode
        {
            NodeId             = 3,
            Size               = new Vector2(DRAG_DROP_BACKGROUND_SIZE),
            TextureCoordinates = Vector2.Zero,
            TextureSize        = new Vector2(DRAG_DROP_BACKGROUND_SIZE),
            WrapMode           = WrapMode.Tile,
            NodeFlags          = NodeFlags.Visible | NodeFlags.Enabled | NodeFlags.EmitsEvents
        };
        DragDropBackgroundNode.LoadTexture(BACKGROUND_TEXTURE, false);
        DragDropBackgroundNode.AttachNode(this);

        IconNode = new IconNode
        {
            NodeId    = 2,
            NodeFlags = NodeFlags.Enabled | NodeFlags.EmitsEvents
        };
        IconNode.AttachNode(this);

        BuildTimelines();

        Data->Nodes[0] = IconNode.NodeId;

        AcceptedType = DragDropType.Everything;
        Payload      = new DragDropPayload();

        InitializeComponentEvents();

        AddEvent(AtkEventType.DragDropBegin,         DragDropBeginHandler);
        AddEvent(AtkEventType.DragDropEnd,           DragDropEndHandler);
        AddEvent(AtkEventType.DragDropInsertAttempt, DragDropInsertAttemptHandler);
        AddEvent(AtkEventType.DragDropInsert,        DragDropInsertHandler);
        AddEvent(AtkEventType.DragDropDiscard,       DragDropDiscardHandler);
        AddEvent(AtkEventType.DragDropClick,         DragDropClickHandler);
        AddEvent(AtkEventType.DragDropRollOver,      DragDropRollOverHandler);
        AddEvent(AtkEventType.DragDropRollOut,       DragDropRollOutHandler);
        AddEvent(AtkEventType.MouseClick,            MouseClickHandler);

        Size = new Vector2(DEFAULT_SIZE);
    }

    public ImageNode DragDropBackgroundNode { get; }

    public IconNode IconNode { get; }

    public Action<DragDropNode>? OnBegin { get; set; }

    public Action<DragDropNode>? OnEnd { get; set; }

    public Action<DragDropNode, DragDropPayload>? OnInsertAttempt { get; set; }

    public Func<DragDropNode, DragDropPayload, bool>? CanAccept { get; set; }

    public Action<DragDropNode, DragDropPayload>? OnPayloadAccepted { get; set; }

    public Action<DragDropNode>? OnDiscard { get; set; }

    public Action<DragDropNode>? OnClicked { get; set; }

    public Action<DragDropNode>? OnRightClick { get; set; }

    public Action<DragDropNode>? OnRollOver { get; set; }

    public Action<DragDropNode>? OnRollOut { get; set; }

    public DragDropPayload Payload
    {
        get;
        set
        {
            field = value ?? new DragDropPayload();
            SyncPayloadToInterface();
        }
    } = new();

    public bool IsEmpty =>
        IconId is 0 &&
        Payload.IsEmpty;

    public bool IsDragging
    {
        get
        {
            var manager = &AtkStage.Instance()->DragDropManager;
            if (!manager->IsDragging)
                return false;

            var selfInterface = &Component->AtkDragDropInterface;
            return manager->DragDrop1 == selfInterface ||
                   manager->DragDrop2 == selfInterface;
        }
    }

    public uint IconId
    {
        get => IconNode.IconId;
        set
        {
            IconNode.IconId    = value;
            IconNode.IsVisible = value is not 0;
        }
    }

    public bool IsIconDisabled
    {
        get => IconNode.IsIconDisabled;
        set => IconNode.IsIconDisabled = value;
    }

    public bool IsFaded
    {
        get => IconNode.IsFaded;
        set => IconNode.IsFaded = value;
    }

    public bool IsInvalid
    {
        get => IconNode.IsInvalid;
        set => IconNode.IsInvalid = value;
    }

    public bool IsAnts
    {
        get => IconNode.IsAnts;
        set => IconNode.IsAnts = value;
    }

    public bool IsMacro
    {
        get => IconNode.IsMacro;
        set => IconNode.IsMacro = value;
    }

    public bool IsRecipe
    {
        get => IconNode.IsRecipe;
        set => IconNode.IsRecipe = value;
    }

    public byte ComboLevel
    {
        get => IconNode.ComboLevel;
        set => IconNode.ComboLevel = value;
    }

    public int Quantity
    {
        get
        {
            var text = Component->GetQuantityText().ToString();
            return int.TryParse(text, out var value) ?
                       value :
                       0;
        }
        set => Component->SetQuantity(value);
    }

    public ReadOnlySeString QuantityString
    {
        get => Component->GetQuantityText().ToString();
        set
        {
            if (value.IsEmpty)
            {
                ClearQuantity();
                return;
            }

            using var _ = SeStringBuilder.Rent(out var builder);
            builder.Append(value);
            Component->SetQuantityText(builder.GetViewAsSpan());
        }
    }

    public DragDropType AcceptedType
    {
        get => Component->AcceptedType;
        set => Component->AcceptedType = value;
    }

    public AtkDragDropInterface.SoundEffectSuppression SoundEffectSuppression
    {
        get => Component->AtkDragDropInterface.DragDropSoundEffectSuppression;
        set => Component->AtkDragDropInterface.DragDropSoundEffectSuppression = value;
    }

    public bool IsDraggable
    {
        get => !Component->Flags.HasFlag(DragDropFlag.Locked);
        set
        {
            if (value)
                Component->Flags &= ~DragDropFlag.Locked;
            else
                Component->Flags |= DragDropFlag.Locked;
        }
    }

    public bool IsClickable
    {
        get => Component->Flags.HasFlag(DragDropFlag.Clickable);
        set
        {
            if (value)
                Component->Flags |= DragDropFlag.Clickable;
            else
                Component->Flags &= ~DragDropFlag.Clickable;
        }
    }

    public bool SkipEnabledCheck
    {
        get => Component->Flags.HasFlag(DragDropFlag.SkipEnabledCheck);
        set
        {
            if (value)
                Component->Flags |= DragDropFlag.SkipEnabledCheck;
            else
                Component->Flags &= ~DragDropFlag.SkipEnabledCheck;
        }
    }

    public bool HideAfterFlyBack
    {
        get => Component->VisibilityFlags.HasFlag(DragDropVisibilityFlag.HideAfterFlyBack);
        set
        {
            if (value)
                Component->VisibilityFlags |= DragDropVisibilityFlag.HideAfterFlyBack;
            else
                Component->VisibilityFlags &= ~DragDropVisibilityFlag.HideAfterFlyBack;
        }
    }

    public DragDropInputMode InputMode
    {
        get => Component->InputMode;
        set => Component->InputMode = value;
    }

    public bool IsBackgroundShown
    {
        get => DragDropBackgroundNode.IsVisible;
        set => DragDropBackgroundNode.IsVisible = value;
    }

    public override Vector2 PreferredSize => new(DEFAULT_SIZE);

    public bool Accepts(DragDropType type) =>
        AcceptedType.Accepts(type);

    public void SetAction
    (
        uint actionId,
        bool withTooltip = true
    )
    {
        if (actionId is 0)
        {
            Clear(withTooltip);
            return;
        }

        IconId  = LuminaWrapper.GetActionIconID(actionId);
        Payload = DragDropPayload.FromAction(actionId);

        if (withTooltip)
        {
            SetActionTooltip
            (
                actionId,
                actionId > CRAFTING_ACTION_THRESHOLD ?
                    DetailKind.CraftingAction :
                    DetailKind.Action
            );
        }
    }

    public void SetGeneralAction
    (
        uint generalActionId,
        bool withTooltip = true
    )
    {
        if (generalActionId is 0)
        {
            Clear(withTooltip);
            return;
        }

        if (LuminaGetter.TryGetRow<GeneralAction>(generalActionId, out var row))
            IconId = (uint)row.Icon;

        Payload = DragDropPayload.FromGeneralAction(generalActionId);

        if (withTooltip)
            SetActionTooltip(generalActionId, DetailKind.GeneralAction);
    }

    public void SetItem
    (
        uint itemId,
        int  quantity    = 0,
        bool withTooltip = true
    )
    {
        if (itemId is 0)
        {
            Clear(withTooltip);
            return;
        }

        IconId  = LuminaWrapper.GetItemIconID(itemId);
        Payload = DragDropPayload.FromItem(itemId);

        if (quantity > 0)
            Quantity = quantity;
        else
            ClearQuantity();

        if (withTooltip)
            ItemTooltip = itemId;
    }

    public void SetMacro
    (
        int              macroIndex,
        uint             iconId,
        bool             isShared = false,
        ReadOnlySeString text     = default
    )
    {
        IconId  = iconId;
        IsMacro = iconId is not 0;
        Payload = DragDropPayload.FromMacro(macroIndex, isShared, text);
    }

    public void ClearQuantity() =>
        Component->SetQuantityText(string.Empty);

    public void Clear(bool clearTooltip = false)
    {
        Payload.Clear();
        SyncPayloadToInterface();

        IconId     = 0;
        IsMacro    = false;
        IsRecipe   = false;
        ComboLevel = 0;
        IsAnts     = false;
        IsInvalid  = false;
        IsFaded    = false;
        ClearQuantity();

        if (!clearTooltip)
            return;

        TextTooltip          = default;
        ActionTooltip        = 0;
        ActionTooltipKind    = DetailKind.Action;
        ItemTooltip          = 0;
        InventoryItemTooltip = null;
    }

    public void CancelDrag()
    {
        if (IsDragging)
            Component->AtkDragDropInterface.Cancel();
    }

    public override void ShowTooltip()
    {
        if (AtkStage.Instance()->DragDropManager.IsDragging)
            return;

        base.ShowTooltip();
    }

    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();

        IconNode.Size                = Size;
        DragDropBackgroundNode.Scale = Size / DRAG_DROP_BACKGROUND_SIZE;
    }

    protected override void OnReceiveEvent
    (
        AtkComponentBase* thisPtr,
        AtkEventType      eventType,
        int               eventParam,
        AtkEvent*         atkEvent,
        AtkEventData*     atkEventData
    )
    {
        if (!IsClickable                        &&
            !IsDraggable                        &&
            eventType is AtkEventType.MouseDown &&
            !atkEventData->IsRightClick)
            return;

        base.OnReceiveEvent(thisPtr, eventType, eventParam, atkEvent, atkEventData);
    }

    private void SyncPayloadToInterface()
    {
        Component->AtkDragDropInterface.DragDropType           = Payload.Type;
        Component->AtkDragDropInterface.DragDropReferenceIndex = Payload.ReferenceIndex;
    }

    private void DragDropBeginHandler
    (
        AtkEventListener* thisPtr,
        AtkEventType      eventType,
        int               eventParam,
        AtkEvent*         atkEvent,
        AtkEventData*     atkEventData
    )
    {
        HideTooltip();
        atkEvent->SetEventIsHandled();
        Payload.ToDragDropInterface(atkEventData->DragDropData.DragDropInterface);
        OnBegin?.Invoke(this);
    }

    private void DragDropEndHandler
    (
        AtkEventListener* thisPtr,
        AtkEventType      eventType,
        int               eventParam,
        AtkEvent*         atkEvent,
        AtkEventData*     atkEventData
    )
    {
        atkEvent->SetEventIsHandled();
        atkEventData->DragDropData.DragDropInterface->GetPayloadContainer()->Clear();
        OnEnd?.Invoke(this);
    }

    private void DragDropInsertAttemptHandler
    (
        AtkEventListener* thisPtr,
        AtkEventType      eventType,
        int               eventParam,
        AtkEvent*         atkEvent,
        AtkEventData*     atkEventData
    )
    {
        if (OnInsertAttempt is null)
            return;

        var payload = DragDropPayload.FromDragDropInterface(atkEventData->DragDropData.DragDropInterface);
        OnInsertAttempt.Invoke(this, payload);
    }

    private void DragDropInsertHandler
    (
        AtkEventListener* thisPtr,
        AtkEventType      eventType,
        int               eventParam,
        AtkEvent*         atkEvent,
        AtkEventData*     atkEventData
    )
    {
        var payload = DragDropPayload.FromDragDropInterface(atkEventData->DragDropData.DragDropInterface);

        if (CanAccept is not null &&
            !CanAccept(this, payload))
            return;

        atkEvent->SetEventIsHandled();
        atkEvent->State.StateFlags  |= AtkEventStateFlags.HasReturnFlags;
        atkEvent->State.ReturnFlags =  1;

        OnPayloadAccepted?.Invoke(this, payload);
    }

    private void DragDropDiscardHandler
    (
        AtkEventListener* thisPtr,
        AtkEventType      eventType,
        int               eventParam,
        AtkEvent*         atkEvent,
        AtkEventData*     atkEventData
    )
    {
        if (OnDiscard is null)
            return;

        atkEvent->SetEventIsHandled();
        atkEvent->State.StateFlags  |= AtkEventStateFlags.HasReturnFlags;
        atkEvent->State.ReturnFlags =  1;

        OnDiscard.Invoke(this);
    }

    private void DragDropClickHandler
    (
        AtkEventListener* thisPtr,
        AtkEventType      eventType,
        int               eventParam,
        AtkEvent*         atkEvent,
        AtkEventData*     atkEventData
    )
    {
        atkEvent->SetEventIsHandled();
        atkEvent->State.StateFlags  |= AtkEventStateFlags.HasReturnFlags;
        atkEvent->State.ReturnFlags =  1;

        OnClicked?.Invoke(this);
    }

    private void MouseClickHandler
    (
        AtkEventListener* thisPtr,
        AtkEventType      eventType,
        int               eventParam,
        AtkEvent*         atkEvent,
        AtkEventData*     atkEventData
    )
    {
        if (!atkEventData->IsRightClick ||
            OnRightClick is null)
            return;

        atkEvent->SetEventIsHandled();
        OnRightClick.Invoke(this);
    }

    private void DragDropRollOverHandler()
    {
        ShowTooltip();
        OnRollOver?.Invoke(this);
    }

    private void DragDropRollOutHandler()
    {
        HideTooltip();
        OnRollOut?.Invoke(this);
    }

    private void BuildTimelines() =>
        AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1, 59)
                .AddLabelPair(1,  10, 1)
                .AddLabelPair(11, 19, 2)
                .AddLabelPair(20, 29, 3)
                .AddLabelPair(30, 39, 7)
                .AddLabelPair(40, 49, 6)
                .AddLabelPair(50, 59, 4)
                .EndFrameSet()
                .Build()
        );

    #region 常量

    private const float  DEFAULT_SIZE              = 40.0f;
    private const float  DRAG_DROP_BACKGROUND_SIZE = 44.0f;
    private const uint   CRAFTING_ACTION_THRESHOLD = 10_0000;
    private const string BACKGROUND_TEXTURE        = "ui/uld/DragTargetA.tex";

    #endregion
}
