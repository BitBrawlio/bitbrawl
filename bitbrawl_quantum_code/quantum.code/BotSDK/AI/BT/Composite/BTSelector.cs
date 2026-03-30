using System;

namespace Quantum
{

  /// <summary>
  /// The selector task is similar to an or operation. It will return success as soon as one of its child tasks return success.
  /// If a child task returns failure then it will sequentially run the next task. If no child task returns success then it will return failure.
  /// </summary>
  [Serializable]
  [AssetObjectConfig(GenerateAssetCreateMenu = false)]
  public unsafe partial class BTSelector : BTComposite
  {
    // ========== PROTECTED METHODS ===============================================================================

    protected override BTStatus OnUpdate(BTParams btParams, ref AIContext aiContext)
    {
      BTStatus status = BTStatus.Success;

      while (GetCurrentChild(btParams.FrameThreadSafe, btParams.Agent) < _childInstances.Length)
      {
        var currentChildId = GetCurrentChild(btParams.FrameThreadSafe, btParams.Agent);
        var child = _childInstances[currentChildId];
        status = child.Execute(btParams, ref aiContext);

        if (status == BTStatus.Abort && btParams.Agent->IsAborting == true)
        {
          return BTStatus.Abort;
        }

        if (status == BTStatus.Failure || status == BTStatus.Abort)
        {
          SetCurrentChild(btParams.FrameThreadSafe, currentChildId + 1, btParams.Agent);
        }
        else
          break;
      }

      return status;
    }

    // ========== INTERNAL METHODS ================================================================================

    internal override bool ChildCompletedRunning(BTParams btParams, BTStatus childResult)
    {
      if (childResult == BTStatus.Abort && btParams.Agent->IsAborting == true)
      {
        return true;
      }

      if (childResult == BTStatus.Failure || childResult == BTStatus.Abort)
      {
        var currentChild = GetCurrentChild(btParams.FrameThreadSafe, btParams.Agent);
        SetCurrentChild(btParams.FrameThreadSafe, currentChild + 1, btParams.Agent);
      }
      else
      {
        SetCurrentChild(btParams.FrameThreadSafe, _childInstances.Length, btParams.Agent);

        // If the child succeeded, then we already know that this sequence succeeded, so we can force it
        SetStatus(btParams.FrameThreadSafe, BTStatus.Success, btParams.Agent);

        // Trigger the debugging callbacks
        BotSDKEditorEvents.BT.InvokeOnNodeSuccess(btParams.Entity, Guid.Value);
        BotSDKEditorEvents.BT.InvokeOnNodeExit(btParams.Entity, Guid.Value);
      }

      return true;
    }
  }
}