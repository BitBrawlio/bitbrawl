using System;

namespace Quantum
{
	[Serializable]
	[AssetObjectConfig(GenerateLinkingScripts = true, GenerateAssetCreateMenu = false, GenerateAssetResetMethod = false)]
	public partial class IsInComboAttack : HFSMDecision
	{
		public override unsafe bool Decide(Frame f, EntityRef entity, ref AIContext aiContext)
		{
			if (!f.Has<ComboCounter>(entity))
				return false;
			
			return f.Get<ComboCounter>(entity).Count <= 2;
		}
	}
}
