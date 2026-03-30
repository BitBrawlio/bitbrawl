using System;
using Photon.Deterministic;

namespace Quantum
{
  public abstract unsafe partial class AIAction
	{
    // ========== PUBLIC MEMBERS ==================================================================================

    [BotSDKHidden]
		public string Label;

		// ========== AIAction INTERFACE ================================================================================

		public virtual void Update(Frame frame, EntityRef entity, ref AIContext aiContext)
		{
			//Log.Info($"{frame.Number} Action {this.GetType().Name}");
		}

		public virtual void Update(FrameThreadSafe frame, EntityRef entity, ref AIContext aiContext)
		{
			Update((Frame)frame, entity, ref aiContext);
		}

		public bool HasRequiredComponents(Frame f, EntityRef entity)
		{
			return
				f.Has<AIBlackboardComponent>(entity) && f.Has<HFSMAgent>(entity) &&
				f.Has<BotController>(entity) && f.Has<Transform2D>(entity) &&
				f.Has<PhysicsCollider2D>(entity);
		}
	}
}
