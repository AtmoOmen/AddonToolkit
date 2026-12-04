using System.Runtime.InteropServices;
using AddonToolkit.Classes;
using AddonToolkit.Enums;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.System.Memory;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.BaseTypes;

/// <summary>
///     Abstract base class for all nodes used in AddonToolkit.
/// </summary>
public abstract unsafe partial class NodeBase : IDisposable
{
    internal const uint NODE_ID_BASE = 100_000_000;

    internal static uint CurrentOffset;

    private static readonly List<NodeBase> deferredDisposeNodes = [];

    private static bool isDeferredDisposeScheduled;

    private static int logIndent = -1;

    internal bool IsAddonRootNode;

    private AtkResNode.Delegates.Destroy destroyFunction = null!;

    private DisposeState                       disposeState;
    private AtkResNode.AtkResNodeVirtualTable* modifiedVirtualTable;

    private AtkResNode.AtkResNodeVirtualTable* originalVirtualTable;

    /// <summary>
    ///     Gets the set of all allocated nodes for this AddonToolkit instance.
    /// </summary>
    internal static HashSet<NodeBase> CreatedNodes { get; } = [];

    /// <summary>
    ///     Indicates whether this instance has been disposed or is in the process of being disposed.
    /// </summary>
    protected internal bool IsDisposed => disposeState is not DisposeState.Alive;

    public abstract AtkResNode* ResNode { get; }

    /// <summary>
    ///     When true, enables hyper verbose node disposal logging.
    /// </summary>
    private static bool EnableFullLogging => false;

    /// <summary>
    ///     Disposes this instance. Has double dispose guards.
    /// </summary>
    /// <remarks>
    ///     Must be invoked from the main game thread.
    /// </remarks>
    public void Dispose()
    {
        if (disposeState is DisposeState.Disposing or DisposeState.Disposed)
            return;

        GC.SuppressFinalize(this);

        if (CustomEventListener.IsDispatchingEvent)
        {
            EnqueueDeferredDispose();
            return;
        }

        DisposeNow();
    }

    /// <summary>
    ///     作为父节点子树的一部分执行释放，跳过仅独立节点需要的原生归属清理。
    /// </summary>
    internal void DisposeFromParent()
    {
        if (disposeState is DisposeState.Disposing or DisposeState.Disposed)
            return;

        if (CustomEventListener.IsDispatchingEvent)
        {
            EnqueueDeferredDispose();
            return;
        }

        DisposeNow(false);
    }

    /// <summary>
    ///     立即回收全部在事件回调用途中入队的节点。
    /// </summary>
    internal static void DrainDeferredDisposalsNow()
    {
        if (isDeferredDisposeScheduled)
        {
            isDeferredDisposeScheduled   =  false;
            IFramework.Instance().Update -= OnDeferredDisposeUpdate;
        }

        if (deferredDisposeNodes.Count is 0)
            return;

        var nodes = deferredDisposeNodes.ToArray();
        deferredDisposeNodes.Clear();

        foreach (var node in nodes)
            node.DisposeNow();
    }

    private void EnqueueDeferredDispose()
    {
        IsVisible = false;

        if (disposeState is DisposeState.PendingDispose)
            return;

        disposeState = DisposeState.PendingDispose;
        deferredDisposeNodes.Add(this);

        if (isDeferredDisposeScheduled)
            return;

        isDeferredDisposeScheduled   =  true;
        IFramework.Instance().Update += OnDeferredDisposeUpdate;
    }

    private static void OnDeferredDisposeUpdate
    (
        IFramework framework
    ) =>
        DrainDeferredDisposalsNow();

    private void DisposeNow
    (
        bool isRootDisposal = true
    )
    {
        if (disposeState is DisposeState.Disposing or DisposeState.Disposed)
            return;

        try
        {
            logIndent++;
            LogIndented($"开始释放节点“{GetType()}”。", true);
            logIndent++;

            if (IFramework.Instance().IsFrameworkUnloading)
            {
                LogIndented("游戏正在关闭，中止了手动释放。", EnableFullLogging);
                return;
            }

            disposeState = DisposeState.Disposing;

            if (!IsNodeValid())
            {
                DLog.Warning("节点无效，中止了释放。");
                return;
            }

            LogIndented("释放悬浮提示事件。", EnableFullLogging);
            UnregisterTooltipEvents();

            LogIndented("清除原生焦点。", EnableFullLogging);
            AtkStage.Instance()->ClearNodeFocus(ResNode);

            LogIndented("从界面分离节点。", EnableFullLogging);

            if (isRootDisposal)
                DetachNode();
            else
                UnlinkFromNative();

            LogIndented("释放时间轴。", EnableFullLogging);
            var timeline = Timeline;
            Timeline          = null;
            ResNode->Timeline = null;

            try
            {
                timeline?.Dispose();
            }
            catch (Exception e)
            {
                DLog.Error(e);
            }

            LogIndented("调用原生释放方法。", EnableFullLogging);
            Dispose(true, false);
        }
        catch (Exception e)
        {
            DLog.Error(e);
        }
        finally
        {
            if (disposeState is DisposeState.Disposing)
                disposeState = DisposeState.Disposed;
            logIndent--;
            LogIndented("释放完成。", true);
            logIndent--;
        }
    }

    /// <summary>
    ///     Implicit operator to convert this instance to a AtkResNode* for cleaner interop.
    /// </summary>
    public static implicit operator AtkResNode*
    (
        NodeBase node
    ) => node.ResNode;

    /// <summary>
    ///     Implicit operator to convert this instance to a AtkEventTarget* for cleaner interop.
    /// </summary>
    public static implicit operator AtkEventTarget*
    (
        NodeBase node
    ) => &node.ResNode->AtkEventTarget;

    /// <summary>
    ///     Implicit operator to convert this instance to a nint node pointer.
    /// </summary>
    public static implicit operator nint
    (
        NodeBase node
    ) => (nint)node.ResNode;

    private static void LogIndented
    (
        string message,
        bool   enableLogging
    )
    {
        if (!enableLogging) return;

        DLog.Verbose(new string(' ', logIndent * 2) + message);
    }

    internal static void WarnLeakedNodes()
    {
        var leakedNodeCount = CreatedNodes.Count(node => !node.IsAddonRootNode && node.ResNode is not null && node.ResNode->ParentNode is null);

        if (leakedNodeCount is not 0)
            DLog.Warning($"有 {leakedNodeCount} 个节点未安全释放。");

        foreach (var node in CreatedNodes.ToArray())
        {
            if (node.ResNode is null) continue;
            if (node.ResNode->ParentNode is not null) continue;
            if (node.IsAddonRootNode) continue;

            DLog.Warning($"强制释放节点“{node.GetType()}”。");
        }
    }

    /// <summary>
    ///     Warning, this is only to ensure there are no memory leaks.
    ///     Ensure you have detached nodes safely from native ui before disposing.
    /// </summary>
    internal static void DisposeNodes()
    {
        foreach (var node in CreatedNodes.ToArray())
        {
            if (node.ResNode is null) continue;
            if (node.ResNode->ParentNode is not null) continue;
            if (node.IsAddonRootNode) continue;

            try
            {
                node.Dispose();
            }
            catch (Exception e)
            {
                DLog.Error(e);
            }
        }
    }

    internal static void RestoreAllNodeVirtualTables()
    {
        foreach (var node in CreatedNodes.ToArray())
        {
            try
            {
                node.RestoreNodeVirtualTable();
            }
            catch (Exception e)
            {
                DLog.Error(e);
            }
        }
    }

    /// <summary>
    ///     释放本节点持有的资源，并清除托管归属关系。
    /// </summary>
    /// <param name="disposing">是否释放节点资源。</param>
    /// <param name="isNativeDestructor">
    ///     是否由原生节点析构回调触发。为真时，原生 ULD 正在遍历所属节点表，不得摘除节点、修改节点表或递归销毁子节点；
    ///     本节点自行分配的资源仍由本节点释放。组件内部节点由组件反初始化时的 ULD 最终释放流程销毁。
    /// </param>
    protected virtual void Dispose
    (
        bool disposing,
        bool isNativeDestructor
    )
    {

        UnregisterTooltipEvents();
        DisposeEvents();

        if (isNativeDestructor)
            overlayNode = null;

        DisableEditMode(NodeEditMode.Move | NodeEditMode.Resize);

        if (!isNativeDestructor)
        {
            foreach (var child in ChildNodes.ToArray())
            {
                child.SuppressNativeUpdate = true;
                child.DisposeFromParent();
            }
        }

        ChildNodes.Clear();
        RemoveParentNodeReferences();
        ParentULDManager = null;
        ParentAddon      = null;
    }

    private bool IsNodeValid()
    {
        if (ResNode is null) return false;
        if (ResNode->VirtualTable is null) return false;
        return ResNode->VirtualTable != AtkEventTarget.StaticVirtualTablePointer;
    }

    /// <summary>
    ///     Replaces the nodes entire virtual table to ensure that C#'s managed space gets notified of the games unmanaged node
    ///     dtor.
    /// </summary>
    protected void BuildVirtualTable()
    {
        // Back up original destructor pointer
        originalVirtualTable = ResNode->VirtualTable;

        // Overwrite virtual table with a custom copy,
        // Note: Currently there are only 2 virtual functions, but there's no harm in copying more for if they ever add more vfuncs to the game.
        modifiedVirtualTable = (AtkResNode.AtkResNodeVirtualTable*)IMemorySpace.GetUISpace()->AllocateZeroedArray<nint>(4);
        NativeMemory.Copy(ResNode->VirtualTable, modifiedVirtualTable, 0x8 * 4);
        ResNode->VirtualTable = modifiedVirtualTable;

        // Pin managed function to virtual table entry
        destroyFunction = Destroy;

        // Replace native destructor with
        modifiedVirtualTable->Destroy = (delegate* unmanaged<AtkResNode*, bool, void>)Marshal.GetFunctionPointerForDelegate(destroyFunction);
    }

    internal virtual void RestoreNodeVirtualTable()
    {
        if (modifiedVirtualTable is null) return;
        if (ResNode is null) return;

        var timeline = Timeline;
        Timeline          = null;
        ResNode->Timeline = null;

        try
        {
            timeline?.Dispose();
        }
        catch (Exception e)
        {
            DLog.Error(e);
        }

        ResNode->VirtualTable = originalVirtualTable;

        IMemorySpace.Free(modifiedVirtualTable, 0x8 * 4);
        modifiedVirtualTable = null;
    }

    /// <summary>
    ///     Pinned managed function that is used to replace the native virtual tables dtor function pointer.
    /// </summary>
    protected void Destroy
    (
        AtkResNode* thisPtr,
        bool        free
    )
    {
        if (disposeState is DisposeState.Disposing or DisposeState.Disposed)
            return;
        disposeState = DisposeState.Disposing;

        var timeline = Timeline;
        Timeline          = null;
        thisPtr->Timeline = null;

        try
        {
            timeline?.Dispose();
        }
        catch (Exception e)
        {
            DLog.Error(e);
        }

        try
        {
            Dispose(true, true);
        }
        catch (Exception e)
        {
            DLog.Error(e);
        }
        finally
        {
            OriginalDestroy(thisPtr, free);
            disposeState = DisposeState.Disposed;
        }

        DLog.Verbose($"原生代码释放了节点“{GetType()}”。");
    }

    // To be invoked from NodeBase.Dispose(bool, bool).
    /// <summary>
    ///     Invokes the original games destroy function without calling back to the native disposal method.
    /// </summary>
    /// <remarks>
    ///     This is intended to be used from <see cref="NodeBase" /> after the managed disposal functions have been invoked.
    /// </remarks>
    protected void OriginalDestroy
    (
        AtkResNode* thisPtr,
        bool        free
    )
    {
        thisPtr->VirtualTable = originalVirtualTable;

        originalVirtualTable->Destroy(thisPtr, free);

        if (modifiedVirtualTable is not null)
        {
            IMemorySpace.Free(modifiedVirtualTable, 0x8 * 4);
            modifiedVirtualTable = null;
        }

        CreatedNodes.Remove(this);
    }

    private enum DisposeState : byte
    {
        Alive          = 0,
        PendingDispose = 1,
        Disposing      = 2,
        Disposed       = 3
    }
}
