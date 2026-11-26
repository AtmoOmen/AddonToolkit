using Dalamud.Plugin.Services;
using AddonToolkit.Internal.Classes;

namespace AddonToolkit.BaseTypes;

public partial class NativeAddon : IDisposable, IAsyncDisposable
{
    private AddonDisposeState     disposeState;
    private TaskCompletionSource? disposeCompletion;

    internal static List<NativeAddon> CreatedAddons { get; } = [];

    /// <summary>
    ///     在游戏主线程发起释放，并等待原生界面完成析构；重复调用等待同一次释放完成。
    /// </summary>
    /// <remarks>
    ///     可以异步等待此方法，禁止同步阻塞游戏主线程。
    /// </remarks>
    public virtual async ValueTask DisposeAsync()
    {
        var completion = await IFramework.Get().Run<Task>
                         (() =>
                             {
                                 disposeCompletion ??= new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                                 Dispose();

                                 if (disposeState is AddonDisposeState.Disposed)
                                     disposeCompletion.TrySetResult();

                                 return disposeCompletion.Task;
                             }
                         ).ConfigureAwait(false);

        await completion.ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    ///     Triggers the disposal of this addon. <br /> <br />
    ///     This will not await the addon to actually close which happens several frames later
    ///     due to the addons closing animation. If you need to fully wait for the window to close use
    ///     <see cref="DisposeAsync" /> and await the result.
    /// </summary>
    /// <code>await thisInstance.DisposeAsync();</code>
    public virtual unsafe void Dispose()
    {
        if (disposeState is not AddonDisposeState.Alive) return;

        if (IsOverlayAddon)
        {
            RestoreVirtualTable();
            disposeState = AddonDisposeState.Disposed;
            CreatedAddons.Remove(this);
            GC.SuppressFinalize(this);
            disposeCompletion?.TrySetResult();
            return;
        }

        IPluginLog.Get().Verbose($"Disposing addon {GetType()}");

        disposeState = AddonDisposeState.Disposing;

        if (InternalAddon is null)
        {
            disposeState = AddonDisposeState.Disposed;
            CreatedAddons.Remove(this);
            disposeCompletion?.TrySetResult();
        }
        else
            Close();

        GC.SuppressFinalize(this);
        // disposeState will be set to Disposed when the game calls Destructor
    }

    internal static void WarnLeakedAddons()
    {
        foreach (var addon in CreatedAddons.ToArray())
        {
            if (addon.IsOverlayAddon) continue;

            IPluginLog.Get().Warning($"Addon {addon.GetType()} was not disposed properly please ensure you call dispose at an appropriate time.");
            IPluginLog.Get().Debug($"Automatically disposing addon {addon.GetType()} as a safety measure.");
        }
    }

    internal static void DisposeAddons()
    {
        var addons = CreatedAddons.ToArray();

        foreach (var addon in addons)
        {
            if (addon.IsOverlayAddon) continue;

            try
            {
                addon.Dispose();
            }
            catch (Exception e)
            {
                IPluginLog.Get().Exception(e);
            }
        }

        foreach (var addon in addons)
        {
            try
            {
                addon.RestoreVirtualTable();
            }
            catch (Exception e)
            {
                IPluginLog.Get().Exception(e);
            }
        }

        CreatedAddons.Clear();
    }

    private enum AddonDisposeState : byte
    {
        Alive     = 0,
        Disposing = 1,
        Disposed  = 2
    }
}
