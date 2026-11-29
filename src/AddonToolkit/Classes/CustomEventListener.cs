using System.Runtime.InteropServices;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.System.Memory;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Classes;

/// <summary>
///     Managed wrapper around a AtkEventListener.
///     This class is intended to be used to wire native events to managed event handlers.
/// </summary>
/// <remarks>
///     This version is specifically to be used for ATK/UI events.
///     原生事件派发期间游戏仍在遍历监听器表，因此回调内触发的释放只会入队，由后续帧统一回收原生物件。
/// </remarks>
public class CustomEventListener : IDisposable, IAsyncDisposable
{
    private static readonly List<nint> deferredFreeListeners = [];

    private static int  activeDispatchDepth;
    private static bool isDeferredFreeScheduled;

    private unsafe AtkEventListener* eventListener;

    private int  instanceDispatchDepth;
    private bool isDisposed;

    private AtkEventListener.Delegates.ReceiveEvent? receiveEventDelegate;
    private AtkEventListener.Delegates.ReceiveEvent? receiveEventWrapper;

    /// <summary>
    ///     Constructs a new <see cref="CustomEventListener" /> instance.
    /// </summary>
    public unsafe CustomEventListener
    (
        AtkEventListener.Delegates.ReceiveEvent eventHandler
    )
    {
        receiveEventDelegate = eventHandler;

        receiveEventWrapper = ReceiveEventWrapper;

        eventListener                     = IMemorySpace.GetUISpace()->MallocZeroed<AtkEventListener>();
        eventListener->VirtualTable       = IMemorySpace.GetUISpace()->AllocateZeroedArray<AtkEventListener.AtkEventListenerVirtualTable>(3);
        eventListener->VirtualTable->Dtor = (delegate* unmanaged<AtkEventListener*, byte, AtkEventListener*>)(delegate* unmanaged<void>)&NullSub;
        eventListener->VirtualTable->ReceiveGlobalEvent =
            (delegate* unmanaged<AtkEventListener*, AtkEventType, int, AtkEvent*, AtkEventData*, void>)(delegate* unmanaged<void>)&NullSub;
        eventListener->VirtualTable->ReceiveEvent =
            (delegate* unmanaged<AtkEventListener*, AtkEventType, int, AtkEvent*, AtkEventData*, void>)Marshal.GetFunctionPointerForDelegate(receiveEventWrapper);
    }

    /// <summary>
    ///     获取当前是否正处于原生事件回调派发过程中。
    /// </summary>
    internal static bool IsDispatchingEvent
        => activeDispatchDepth > 0;

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        await IFramework.Instance().Run(Dispose);
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc />
    public virtual unsafe void Dispose()
    {
        if (isDisposed)
            return;

        isDisposed           = true;
        receiveEventDelegate = null;
        receiveEventWrapper  = null;
        GC.SuppressFinalize(this);

        var listener = eventListener;
        eventListener = null;

        if (listener is null)
            return;

        if (instanceDispatchDepth > 0 ||
            IsDispatchingEvent)
        {
            deferredFreeListeners.Add((nint)listener);
            ScheduleDeferredFree();
            return;
        }

        FreeListener(listener);
    }

    /// <summary>
    ///     标记进入原生事件回调派发, 嵌套派发会累加深度。
    /// </summary>
    internal static void EnterDispatch()
        => activeDispatchDepth++;

    /// <summary>
    ///     标记离开原生事件回调派发。
    /// </summary>
    internal static void ExitDispatch()
        => activeDispatchDepth = Math.Max(0, activeDispatchDepth - 1);

    /// <summary>
    ///     回收全部在回调用途中入队的原生监听器。
    /// </summary>
    internal static unsafe void DrainDeferredFreesNow()
    {
        if (isDeferredFreeScheduled)
        {
            isDeferredFreeScheduled = false;
            IFramework.Instance().Update -= OnFrameworkUpdate;
        }

        if (deferredFreeListeners.Count is 0)
            return;

        if (IFramework.Instance().IsFrameworkUnloading)
        {
            deferredFreeListeners.Clear();
            return;
        }

        foreach (var listener in deferredFreeListeners)
            FreeListener((AtkEventListener*)listener);

        deferredFreeListeners.Clear();
    }

    /// <summary>
    ///     Public implicit operator to be able to use this instance as a AtkEventListener* directly.
    /// </summary>
    public static unsafe implicit operator AtkEventListener*
    (
        CustomEventListener listener
    ) => listener.eventListener;

    [UnmanagedCallersOnly]
    private static void NullSub() { }

    private static unsafe void FreeListener
    (
        AtkEventListener* listener
    )
    {
        if (listener is null)
            return;

        IMemorySpace.Free(listener->VirtualTable);
        IMemorySpace.Free(listener);
    }

    private static void ScheduleDeferredFree()
    {
        if (isDeferredFreeScheduled)
            return;

        isDeferredFreeScheduled = true;
        IFramework.Instance().Update += OnFrameworkUpdate;
    }

    private static void OnFrameworkUpdate
    (
        IFramework framework
    ) =>
        DrainDeferredFreesNow();

    private unsafe void ReceiveEventWrapper
    (
        AtkEventListener* thisPtr,
        AtkEventType      eventType,
        int               param,
        AtkEvent*         eventObject,
        AtkEventData*     data
    )
    {
        EnterDispatch();
        instanceDispatchDepth++;

        try
        {
            receiveEventDelegate?.Invoke(thisPtr, eventType, param, eventObject, data);
        }
        catch (Exception e)
        {
            DLog.Error(e);
        }
        finally
        {
            instanceDispatchDepth--;
            ExitDispatch();
        }
    }
}
