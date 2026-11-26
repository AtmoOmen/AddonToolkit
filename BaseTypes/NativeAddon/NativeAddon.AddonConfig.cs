using System.Numerics;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Component.GUI;
using AddonToolkit.Internal.Classes;

namespace AddonToolkit.BaseTypes;

public unsafe partial class NativeAddon
{
    private AddonConfig LoadAddonConfig()
    {
        if (AddonToolkitLibrary.AddonConfigFile is null)
        {
            IPluginLog.Instance().Error("Addon Config File failed to load. AddonToolkit.InitialzeAsync was not called or failed.");
            return new AddonConfig();
        }

        return AddonToolkitLibrary.AddonConfigFile.GetAddonConfig(InternalName);
    }

    private void SaveAddonConfig()
    {
        if (AddonToolkitLibrary.AddonConfigFile is null)
        {
            IPluginLog.Instance().Error("Addon Config File failed to load. AddonToolkit.InitialzeAsync was not called or failed.");
            return;
        }

        var addonConfig = LoadAddonConfig();
        addonConfig.Position = new Vector2(InternalAddon->X, InternalAddon->Y);
        addonConfig.Scale    = InternalAddon->Scale / AtkUnitBase.GetGlobalUIScale();

        Task.Run(AddonToolkitLibrary.AddonConfigFile.SaveAsync);
    }
}
