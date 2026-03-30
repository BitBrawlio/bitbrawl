using System;
using Photon.Deterministic;

namespace Quantum
{
	[Serializable]
	[AssetObjectConfig(GenerateLinkingScripts = true, GenerateAssetCreateMenu = false, GenerateAssetResetMethod = false)]
	public unsafe partial class BlackboardSetRandomFP : AIAction
	{
		
		public AIBlackboardValueKey CurrentKey;
		public AIBlackboardValueKey TargetKey;
		public AIParamFP MinValue;
		public AIParamFP MaxValue;
		
		public override unsafe void Update(Frame f, EntityRef entity, ref AIContext aiContext)
		{
			base.Update(f, entity, ref aiContext);
			
			if (!HasRequiredComponents(f, entity))
				return;
			
			var blackboard = f.Unsafe.GetPointer<AIBlackboardComponent>(entity);
			var agent = f.Get<HFSMAgent>(entity);
			var config = agent.GetConfig(f);
			
			// Current (reset to 0)
			blackboard->Set(f, CurrentKey.Key, FP._0);
			
			// Target (random)
			var minValue = MinValue.Resolve(f, entity, blackboard, config, ref aiContext);
			var maxValue = MaxValue.Resolve(f, entity, blackboard, config, ref aiContext);
			var random = f.RNG->NextInclusive(minValue, maxValue);
			blackboard->Set(f, TargetKey.Key, random);
		}
	}
}