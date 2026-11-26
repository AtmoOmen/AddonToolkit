using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Extensions;

/// <summary>
///     Extension methods for AtkStage.
/// </summary>
public static unsafe class AtkStageExtensions
{
    extension
    (
        ref AtkStage atkStage
    )
    {
        /// <summary>
        ///     在节点释放前，清除输入管理器和碰撞管理器保存的该节点引用，避免后续帧继续分发事件至已释放的节点。
        /// </summary>
        /// <param name="targetNode">即将释放的节点。</param>
        public void ClearNodeFocus
        (
            AtkResNode* targetNode
        )
        {
            if (targetNode is null) return;

            var inputManager = atkStage.AtkInputManager;

            if (inputManager->FocusedNode == targetNode)
                inputManager->FocusedNode = null;

            if ((AtkResNode*)atkStage.AtkCollisionManager->IntersectingCollisionNode == targetNode)
                atkStage.AtkCollisionManager->IntersectingCollisionNode = null;

            for (var index = 0; index < inputManager->SavedMouseClicksCollisionNodes.Length; index++)
            {
                if ((AtkResNode*)inputManager->SavedMouseClicksCollisionNodes[index].Value != targetNode)
                    continue;

                inputManager->SavedMouseClicksCollisionNodes[index] = null;
                inputManager->SavedMouseClicks[index]               = default;
            }

            foreach (ref var focusEntry in atkStage.AtkInputManager->FocusList)
            {
                if (focusEntry.AtkEventListener is null) continue;

                if (focusEntry.AtkEventTarget == targetNode)
                {
                    focusEntry.AtkEventTarget = null;
                    focusEntry.FocusParam     = 0;

                    var addon = (AtkUnitBase*)focusEntry.AtkEventListener;

                    foreach (ref var node in addon->AdditionalFocusableNodes)
                    {
                        if (node.Value == targetNode)
                            node = null;
                    }
                }
            }
        }
    }
}
