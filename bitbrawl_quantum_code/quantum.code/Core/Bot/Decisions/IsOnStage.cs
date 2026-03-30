using System;
using Photon.Deterministic;

namespace Quantum
{
	[Serializable]
	[AssetObjectConfig(GenerateLinkingScripts = true, GenerateAssetCreateMenu = false, GenerateAssetResetMethod = false)]
	public unsafe partial class IsOnStage : HFSMDecision
	{
		public override bool Decide(Frame f, EntityRef entity, ref AIContext aiContext)
		{
			return GameplayUtilities.IsOnStage(f, entity);
		}
	}
}
