using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using Dalamud.Game.Command;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using AddonToolkit.BaseTypes;
using AddonToolkit.Classes;
using AddonToolkit.Controllers;
using AddonToolkit.Debug;
using OmenTools;
using OmenTools.OmenService;
using OmenTools.Threading;

namespace AddonToolkit;

/// <summary>
///     管理 AddonToolkit 的初始化、原生界面资源及异步卸载。
/// </summary>
public static class AddonToolkitLibrary
{
    internal static ConcurrentDictionary<nint, Type>? AllocatedNodes;

    internal static readonly List<NativeAddonController> AddonControllers = [];

    internal static ResourceManager? ResourceManager;
    internal static CultureInfo?     CurrentCulture;

    internal static AddonConfigFile? AddonConfigFile;

    private static DebugWindow? debugWindow;

    /// <summary>
    ///     在 OmenTools 完成初始化后加载界面配置，并在游戏线程初始化原生界面回调与调试功能。
    /// </summary>
    /// <param name="cancellationToken">取消尚未执行的初始化操作。</param>
    public static async Task InitAsync
    (
        CancellationToken cancellationToken = default
    )
    {
        if (!DService.IsInitialized)
            throw new InvalidOperationException("初始化 AddonToolkit 前必须先初始化 OmenTools。");

        cancellationToken.ThrowIfCancellationRequested();

        AllocatedNodes  = IDalamudPluginInterface.Instance().GetOrCreateData(NODE_DATA_SHARE_KEY, () => new ConcurrentDictionary<nint, Type>());
        AddonConfigFile = await LoadAddonConfigFileAsync().ConfigureAwait(false);

        await IFramework.Instance().Run
        (
            () =>
            {
                NativeAddon.InitializeCloseCallback();
                RegisterDebugHelpers();
            },
            cancellationToken
        ).ConfigureAwait(false);

        DLog.Debug($"[AddonToolkit] 为插件“{IDalamudPluginInterface.Instance().InternalName}”初始化成功。");
    }

    /// <summary>
    ///     在 OmenTools 卸载前释放调试入口、控制器、原生界面和节点，并归还共享数据。
    /// </summary>
    public static async Task DisposeAsync()
    {
        var framework = IFramework.Instance();

        await framework.Run
        (() =>
            {
                if (debugWindow is not null)
                {
                    CommandManager.Instance().RemoveCommand($"/atkdebug_{IDalamudPluginInterface.Instance().InternalName}");
                    WindowManager.Instance().RemoveWindow(debugWindow);
                    debugWindow = null;
                }

                NativeAddon.DisposeCloseCallback();
            }
        ).ConfigureAwait(false);

        var controllers = await framework.Run(() => AddonControllers.ToArray()).ConfigureAwait(false);
        await DisposeObjectsAsync(controllers, static controller => controller.Dispose()).ConfigureAwait(false);

        await framework.Run
        (() =>
            {
                NodeBase.DrainDeferredDisposalsNow();
                CustomEventListener.DrainDeferredFreesNow();
                NodeBase.WarnLeakedNodes();
                NativeAddon.WarnLeakedAddons();
            }
        ).ConfigureAwait(false);

        try
        {
            var addons = await framework.Run(() => NativeAddon.CreatedAddons.ToArray()).ConfigureAwait(false);

            await Task.WhenAll
            (
                addons.Where(static addon => !addon.IsOverlayAddon)
                      .Select(static addon => addon.DisposeAsync().AsTask())
            ).ConfigureAwait(false);

            await DisposeObjectsAsync(addons, static addon => addon.RestoreVirtualTable()).ConfigureAwait(false);
            await framework.Run(NativeAddon.CreatedAddons.Clear).ConfigureAwait(false);

            var nodes = await framework.Run(() => NodeBase.CreatedNodes.ToArray()).ConfigureAwait(false);
            await DisposeObjectsAsync(nodes, DisposeDetachedNode).ConfigureAwait(false);
        }
        finally
        {
            var nodes = await framework.Run(() => NodeBase.CreatedNodes.ToArray()).ConfigureAwait(false);
            await DisposeObjectsAsync(nodes, static node => node.RestoreNodeVirtualTable()).ConfigureAwait(false);
            await framework.Run
            (() =>
                {
                    IDalamudPluginInterface.Instance().RelinquishData(NODE_DATA_SHARE_KEY);
                    AllocatedNodes  = null;
                    AddonConfigFile = null;
                    ResourceManager = null;
                    CurrentCulture  = null;
                }
            ).ConfigureAwait(false);
        }
    }

    /// <summary>
    ///     设置 AddonToolkit 解析枚举时使用的资源管理器。
    /// </summary>
    public static void SetResourceManager
    (
        ResourceManager resourceManager
    ) =>
        ResourceManager = resourceManager;

    /// <summary>
    ///     设置 AddonToolkit 解析枚举时使用的区域性。
    /// </summary>
    public static void SetCurrentCulture
    (
        CultureInfo culture
    ) =>
        CurrentCulture = culture;

    internal static string GetAssetPath
    (
        string assetName
    ) =>
        Path.Combine
        (
            IDalamudPluginInterface.Instance().AssemblyLocation.DirectoryName ?? throw new InvalidOperationException("无法获取插件程序集所在目录。"),
            "Assets",
            assetName
        );

    /// <summary>
    ///     加载界面配置，并迁移原有的独立窗口配置。
    /// </summary>
    private static async Task<AddonConfigFile> LoadAddonConfigFileAsync()
    {
        var configFile = await AddonConfigFile.LoadAsync();
        await configFile.TryMigrateOldConfigs();

        return configFile;
    }

    [Conditional("DEBUG")]
    private static void RegisterDebugHelpers()
    {
        CommandManager.Instance().AddCommand
        (
            $"/atkdebug_{IDalamudPluginInterface.Instance().InternalName}",
            new CommandInfo(CommandHandler)
            {
                HelpMessage = "开启或关闭 AddonToolkit 调试界面。"
            }
        );

        debugWindow = new DebugWindow();
        WindowManager.Instance().AddWindow(debugWindow);
    }

    private static void CommandHandler
    (
        string command,
        string arguments
    )
    {
        if (command != $"/atkdebug_{IDalamudPluginInterface.Instance().InternalName}") return;

        debugWindow?.IsOpen = !debugWindow.IsOpen;
    }


    private static Task DisposeObjectsAsync<T>
    (
        IReadOnlyList<T> objects,
        Action<T>        dispose
    ) =>
        FrameworkWorkScheduler.RunAsync
        (
            objects,
            item =>
            {
                try
                {
                    dispose(item);
                }
                catch (Exception ex)
                {
                    DLog.Error(ex);
                }
            }
        );

    private static unsafe void DisposeDetachedNode
    (
        NodeBase node
    )
    {
        if (node.ResNode is null                 ||
            node.ResNode->ParentNode is not null ||
            node.IsAddonRootNode)
            return;

        node.Dispose();
    }

    #region 常量

    private const string NODE_DATA_SHARE_KEY = "TypeMappedCustomNodes";

    #endregion
}
