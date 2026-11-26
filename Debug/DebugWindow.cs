using System.Numerics;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;

namespace AddonToolkit.Debug;

internal class DebugWindow : Window
{
    public DebugWindow() : base($"AddonToolkit Debug Window - {AddonToolkitLibrary.PluginInterface.InternalName}") =>
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(300.0f, 300.0f)
        };

    public override void Draw()
    {
        using var tabBar = ImRaii.TabBar("DebugTabsTabBar");
        if (!tabBar) return;

        NodeDebugTab.Draw();
        AddonDebugTab.Draw();
    }
}
