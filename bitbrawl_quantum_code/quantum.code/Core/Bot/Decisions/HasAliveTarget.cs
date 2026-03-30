using System;

namespace Quantum
{
	[Serializable]
	[AssetObjectConfig(GenerateLinkingScripts = true, GenerateAssetCreateMenu = false, GenerateAssetResetMethod = false)]
	public partial class HasAliveTarget : HFSMDecision
	{
		public override unsafe bool Decide(Frame f, EntityRef entity, ref AIContext aiContext)
		{
			if (!f.Has<BotController>(entity))
				return false;

			BotController controller = f.Get<BotController>(entity);

			return f.Exists(controller.targetRef) && GameplayUtilities.IsAlive(f, controller.targetRef);
		}
	}
}
