using System;

namespace Quantum
{
	[Serializable]
	[AssetObjectConfig(GenerateLinkingScripts = true, GenerateAssetCreateMenu = false, GenerateAssetResetMethod = false)]
	public unsafe partial class BlackboardUpdateTimer : AIAction
	{
		public AIBlackboardValueKey CurrentKey;
		public AIBlackboardValueKey TargetKey;
		
		public AIParamString EventName;
		
		public override unsafe void Update(Frame f, EntityRef entity, ref AIContext aiContext)
		{
			base.Update(f, entity, ref aiContext);

			if (!HasRequiredComponents(f, entity))
				return;
			
			var bb = f.Unsafe.GetPointer<AIBlackboardComponent>(entity);
			
			// Get values
			var currentAmount = bb->GetFP(f, CurrentKey.Key);
			var targetAmount = bb->GetFP(f, TargetKey.Key);
			
			// Update current timer
			currentAmount += f.Global->DeltaTime;
			bb->Set(f, CurrentKey.Key, currentAmount);
			
			// When condition met send event to HFSM
			if (currentAmount >= targetAmount)
			{
				var agent = f.Unsafe.GetPointer<HFSMAgent>(entity);
				var config = agent->GetConfig(f);
				
				string eventName = EventName.Resolve(f, entity, bb, config);
				HFSMManager.TriggerEvent(f, entity, eventName);
			}
		}
	}
}