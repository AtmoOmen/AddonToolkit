using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Internal.Classes;

internal class EventHandlerInfo
{
    public Action?                                  OnActionDelegate;
    public AtkEventListener.Delegates.ReceiveEvent? OnReceiveEventDelegate;
}
