using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.BaseTypes;

public abstract unsafe partial class NodeBase
{
    internal void AddToObjectList(ref AtkUldManager manager)
    {
        if (!manager.HasObjectList)
            return;

        var oldSize = manager.Objects->NodeCount;
        manager.AddNodeToObjectList(ResNode);

        foreach (var child in GetLocalChildren(this))
            manager.AddNodeToObjectList(child.ResNode);

        if (manager.Objects->NodeCount != oldSize && !SuppressNativeUpdate)
            manager.UpdateDrawNodeList();
    }

    private void RemoveFromObjectList(ref AtkUldManager manager)
    {
        if (!manager.HasObjectList)
            return;

        var oldSize = manager.Objects->NodeCount;
        manager.RemoveNodeFromObjectList(ResNode);

        foreach (var child in GetLocalChildren(this))
            manager.RemoveNodeFromObjectList(child.ResNode);

        if (manager.Objects->NodeCount != oldSize && !SuppressNativeUpdate)
            manager.UpdateDrawNodeList();
    }
}
