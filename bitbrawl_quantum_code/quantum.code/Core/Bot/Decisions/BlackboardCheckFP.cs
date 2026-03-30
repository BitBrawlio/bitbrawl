using System;
using Photon.Deterministic;

namespace Quantum
{
	public enum EValueComparison
	{
		None,
		LessThan,
		MoreThan,
		EqualTo,
	}

	[Serializable]
	[AssetObjectConfig(GenerateLinkingScripts = true, GenerateAssetCreateMenu = false, GenerateAssetResetMethod = false)]
	public partial class CheckBlackboardFP : HFSMDecision
	{
		public EValueComparison Comparison = EValueComparison.MoreThan;
		public AIBlackboardValueKey Key;
		public AIParamFP DesiredValue = FP._1;

		public override unsafe bool Decide(Frame f, EntityRef entity, ref AIContext aiContext)
		{
			if (!f.Has<AIBlackboardComponent>(entity) || !f.Has<HFSMAgent>(entity))
				return false;
			
			var blackboard = f.Unsafe.GetPointer<AIBlackboardComponent>(entity);

			var agent = f.Unsafe.GetPointer<HFSMAgent>(entity);
			var aiConfig = agent->GetConfig(f);

			var comparisonValue = DesiredValue.Resolve(f, entity, blackboard, aiConfig, ref aiContext);
			var currentAmount = blackboard->GetInteger(f, Key.Key);

			switch (Comparison)
			{
				case EValueComparison.LessThan: return currentAmount < comparisonValue;
				case EValueComparison.MoreThan: return currentAmount > comparisonValue;
				case EValueComparison.EqualTo: return currentAmount == comparisonValue;
				default: return false;
			}
		}
	}
}