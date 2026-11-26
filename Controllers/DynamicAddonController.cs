using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Component.GUI;
using AddonToolkit.Interfaces;
using AddonToolkit.UiOverlay;

namespace AddonToolkit.Controllers;

/// <summary>
///     Addon controller for dynamically managing addons, typical use case is intended to
///     be for a single tasks, that can apply to one or many addons at once.
/// </summary>
public class DynamicAddonController : IAddonEventController<AtkUnitBase>, IDisposable, IAsyncDisposable
{
    private readonly HashSet<string> trackedAddons = [];
    private          bool            isEnabled;

    /// <summary>
    ///     Addon names to bind to.
    /// </summary>
    /// <exception cref="Exception">
    ///     Throws when attempting to attach to NamePlate, use <see cref="OverlayController" />
    ///     instead.
    /// </exception>
    public required List<string> AddonNames
    {
        init
        {
            if (value.Any(name => name is "NamePlate"))
                throw new Exception("Attaching to NamePlate is not supported. Use OverlayController Instead");

            foreach (var addonName in value)
                AddAddon(addonName);
        }
    }

    /// <inheritdoc />
    /// >
    public IAddonEventController<AtkUnitBase>.AddonControllerEvent? OnSetup { get; init; }

    /// <inheritdoc />
    /// >
    public IAddonEventController<AtkUnitBase>.AddonControllerEvent? OnFinalize { get; init; }

    /// <inheritdoc />
    /// >
    public IAddonEventController<AtkUnitBase>.AddonControllerEvent? OnPreRefresh { get; init; }

    /// <inheritdoc />
    /// >
    public IAddonEventController<AtkUnitBase>.AddonControllerEvent? OnRefresh { get; init; }

    /// <inheritdoc />
    /// >
    public IAddonEventController<AtkUnitBase>.AddonControllerEvent? OnUpdate { get; init; }

    /// <inheritdoc />
    /// >
    public IAddonEventController<AtkUnitBase>.AddonControllerEvent? OnDraw { get; init; }

    /// <inheritdoc />
    /// >
    public IAddonEventController<AtkUnitBase>.AddonControllerEvent? OnPreUpdate { get; init; }

    /// <inheritdoc />
    /// >
    public void Enable()
    {
        foreach (var name in trackedAddons)
            AddListeners(name);

        isEnabled = true;
    }

    /// <inheritdoc />
    /// >
    public async Task EnableAsync()
    {
        await Task.WhenAll(trackedAddons.Select(AddListenersAsync));

        isEnabled = true;
    }

    /// <inheritdoc />
    /// >
    public void Disable()
    {
        isEnabled = false;

        foreach (var name in trackedAddons)
            RemoveListeners(name);
    }

    /// <inheritdoc />
    /// >
    public async Task DisableAsync()
    {
        isEnabled = false;

        await Task.WhenAll(trackedAddons.Select(RemoveListenersAsync));
    }

    /// <inheritdoc />
    /// >
    public async ValueTask DisposeAsync()
    {
        IAddonLifecycle.Instance().UnregisterListener(OnAddonEvent);

        await DisableAsync();
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        IAddonLifecycle.Instance().UnregisterListener(OnAddonEvent);
        Disable();
        GC.SuppressFinalize(this);
    }

    /// <summary>
    ///     Adds an addon to the tracked addons list.
    /// </summary>
    public void AddAddon
    (
        string name
    )
    {
        if (name is "NamePlate")
        {
            IPluginLog.Instance().Error("Attaching to NamePlate is not supported. Use OverlayController instead.");
            return;
        }

        trackedAddons.Add(name);

        if (isEnabled)
            AddListeners(name);
    }

    /// <summary>
    ///     Removes an addon from the tracked addons list.
    /// </summary>
    /// <param name="name"></param>
    public void RemoveAddon
    (
        string name
    )
    {
        trackedAddons.Remove(name);

        if (isEnabled)
            RemoveListeners(name);
    }

    private unsafe void OnAddonEvent
    (
        AddonEvent type,
        AddonArgs  args
    )
    {
        var addon = (AtkUnitBase*)args.Addon.Address;

        switch (type)
        {
            case AddonEvent.PostSetup:
                OnSetup?.Invoke(addon);
                return;

            case AddonEvent.PreFinalize:
                OnFinalize?.Invoke(addon);
                return;

            case AddonEvent.PreRefresh or AddonEvent.PreRequestedUpdate:
                OnPreRefresh?.Invoke(addon);
                return;

            case AddonEvent.PostRefresh or AddonEvent.PostRequestedUpdate:
                OnRefresh?.Invoke(addon);
                return;

            case AddonEvent.PreUpdate:
                OnPreUpdate?.Invoke(addon);
                return;

            case AddonEvent.PostUpdate:
                OnUpdate?.Invoke(addon);
                return;

            case AddonEvent.PreDraw:
                OnDraw?.Invoke(addon);
                return;
        }
    }

    private unsafe void AddListeners
    (
        string name
    )
    {
        RegisterListeners(name);

        var addon = RaptureAtkUnitManager.Instance()->GetAddonByName(name);
        if (addon is not null)
            OnSetup?.Invoke(addon);
    }

    private async Task AddListenersAsync
    (
        string name
    )
    {
        RegisterListeners(name);

        await IFramework.Instance().Run
        (() =>
            {
                unsafe
                {
                    var addon = RaptureAtkUnitManager.Instance()->GetAddonByName(name);
                    if (addon is not null)
                        OnSetup?.Invoke(addon);
                }
            }
        );
    }

    private unsafe void RemoveListeners
    (
        string name
    )
    {
        UnregisterListeners(name);

        var addon = RaptureAtkUnitManager.Instance()->GetAddonByName(name);
        if (addon is not null)
            OnFinalize?.Invoke(addon);
    }

    private async Task RemoveListenersAsync
    (
        string name
    )
    {
        UnregisterListeners(name);

        await IFramework.Instance().Run
        (() =>
            {
                unsafe
                {
                    var addon = RaptureAtkUnitManager.Instance()->GetAddonByName(name);
                    if (addon is not null)
                        OnFinalize?.Invoke(addon);
                }
            }
        );
    }

    private void RegisterListeners
    (
        string name
    )
    {
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PostSetup,           name, OnAddonEvent);
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PreFinalize,         name, OnAddonEvent);
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PreRefresh,          name, OnAddonEvent);
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PreRequestedUpdate,  name, OnAddonEvent);
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PreUpdate,           name, OnAddonEvent);
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PostRefresh,         name, OnAddonEvent);
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PostRequestedUpdate, name, OnAddonEvent);
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PostUpdate,          name, OnAddonEvent);
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PreDraw,             name, OnAddonEvent);
    }

    private void UnregisterListeners
    (
        string name
    )
    {
        IAddonLifecycle.Instance().UnregisterListener(AddonEvent.PostSetup,           name, OnAddonEvent);
        IAddonLifecycle.Instance().UnregisterListener(AddonEvent.PreFinalize,         name, OnAddonEvent);
        IAddonLifecycle.Instance().UnregisterListener(AddonEvent.PreRefresh,          name, OnAddonEvent);
        IAddonLifecycle.Instance().UnregisterListener(AddonEvent.PreRequestedUpdate,  name, OnAddonEvent);
        IAddonLifecycle.Instance().UnregisterListener(AddonEvent.PreUpdate,           name, OnAddonEvent);
        IAddonLifecycle.Instance().UnregisterListener(AddonEvent.PostRefresh,         name, OnAddonEvent);
        IAddonLifecycle.Instance().UnregisterListener(AddonEvent.PostRequestedUpdate, name, OnAddonEvent);
        IAddonLifecycle.Instance().UnregisterListener(AddonEvent.PostUpdate,          name, OnAddonEvent);
        IAddonLifecycle.Instance().UnregisterListener(AddonEvent.PreDraw,             name, OnAddonEvent);
    }
}
