using System;
using Photon.Deterministic;

namespace Quantum
{
	[Serializable]
	[AssetObjectConfig(GenerateLinkingScripts = true, GenerateAssetCreateMenu = false, GenerateAssetResetMethod = false)]
	public unsafe partial class IsInAttackRange : HFSMDecision
	{
		public AIParamFP Range;
		public override bool Decide(Frame f, EntityRef entity, ref AIContext aiContext)
		{
			var controller = f.Unsafe.GetPointer<BotController>(entity);

			if (!controller->targetRef.IsValid)
				return false;

			if (!f.Has<Transform2D>(entity) || !f.Has<Transform2D>(controller->targetRef))
				return false;
            
			Transform2D t1 = f.Get<Transform2D>(entity);
			Transform2D t2 = f.Get<Transform2D>(controller->targetRef);
            
			AIConfig config = f.FindAsset<AIConfig>(f.Get<HFSMAgent>(entity).Config.Id);
			AIBlackboardComponent* blackboard = f.Unsafe.GetPointer<AIBlackboardComponent>(entity);

			FP range = Range.Resolve(f, entity, blackboard, config);

			return FPVector2.Distance(t1.Position, t2.Position) <= range;
		}
	}
}
