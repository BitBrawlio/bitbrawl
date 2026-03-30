using Photon.Deterministic;

namespace Quantum
{
	/**
	 * Untested but might be handy in the future
	 */
	[System.Serializable]
	public unsafe class DiceRoll : HFSMDecision
	{
		public AIParamFP Input;
		public AIParamFP SuccessThreshold;

		public override bool Decide(Frame f, EntityRef entity, ref AIContext aiContext)
		{
			var blackboard = f.Unsafe.GetPointer<AIBlackboardComponent>(entity);
			var config = f.FindAsset<AIConfig>(f.Get<HFSMAgent>(entity).Config.Id);

			FP input = Input.Resolve(f, entity, blackboard, config);
			FP expected = SuccessThreshold.Resolve(f, entity, blackboard, config);

			if (input < expected)
			{
				return true;
			}
			else
			{
				return false;
			}
		}
	}
}
