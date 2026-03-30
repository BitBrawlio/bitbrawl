using Photon.Deterministic;
using System;

namespace Quantum
{
	public abstract unsafe partial class HFSMDecision
	{
		// ========== PUBLIC MEMBERS ==================================================================================

    [BotSDKHidden]
    public string Label;

		// ========== HFSMDecision INTERFACE ==========================================================================

		public virtual Boolean Decide(Frame f, EntityRef entity, ref AIContext aiContext)
		{
			return false;
		}

		public virtual Boolean DecideThreadSafe(FrameThreadSafe frame, EntityRef entity, ref AIContext aiContext)
		{
			return Decide((Frame)frame, entity, ref aiContext);
		}
	}
}
