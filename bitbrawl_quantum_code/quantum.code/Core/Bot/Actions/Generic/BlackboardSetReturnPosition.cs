using System;
using System.Collections.Generic;
using Photon.Deterministic;

namespace Quantum
{
	[Serializable]
	[AssetObjectConfig(GenerateLinkingScripts = true, GenerateAssetCreateMenu = false, GenerateAssetResetMethod = false)]
	public unsafe partial class BlackboardSetReturnPosition : AIAction
	{
		public override unsafe void Update(Frame f, EntityRef entity, ref AIContext aiContext)
		{
			base.Update(f, entity, ref aiContext);
			
			if (!HasRequiredComponents(f, entity))
				return;
			
			var bb = f.Unsafe.GetPointer<AIBlackboardComponent>(entity);
			var transform2D = f.Get<Transform2D>(entity);
			
			// If we find nothing we'll use zero for now
			FPVector2 returnPosition = FPVector2.Zero;

			// Small margin from the edges to prevent us going very close to the edge again
			var marginX = FP._3;
			
			// Get a random position on each platform, we'll choose the closest one after since that would be most natural
			List<FPVector2> randoms = new List<FPVector2>();
			
			foreach (var platform in f.RuntimeConfig.Platforms)
			{
				// Skip platform when we've multiple platforms and we're below the current platform
				if (f.RuntimeConfig.Platforms.Count > 1 &&
				    transform2D.Position.X > platform.LeftPosition - marginX &&
				    transform2D.Position.X < platform.RightPosition + marginX)
				{
					continue;
				}
				
				var randomX = f.RNG->NextInclusive(platform.LeftPosition + marginX, platform.RightPosition - marginX);
				randoms.Add(new FPVector2(randomX, platform.TopPosition + FP._0_75));
			}
			
			FP closestDistance = FP.MaxValue;
			foreach (FPVector2 random in randoms)
			{
				FP currentDistance = FPVector2.Distance(transform2D.Position, random);
				
				if (currentDistance > closestDistance)
					continue;
				
				closestDistance = currentDistance;
				returnPosition = random;
			}
			
			bb->Set(f, AIConstants.BB_POSITION_TARGET, returnPosition);
		}
	}
}