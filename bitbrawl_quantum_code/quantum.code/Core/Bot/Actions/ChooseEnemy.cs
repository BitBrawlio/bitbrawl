using System;
using Photon.Deterministic;

namespace Quantum
{
	[Serializable]
	[AssetObjectConfig(GenerateLinkingScripts = true, GenerateAssetCreateMenu = false, GenerateAssetResetMethod = false)]
	public unsafe partial class ChooseEnemy : AIAction
	{
		public override void Update(Frame f, EntityRef entity, ref AIContext aiContext)
		{
			base.Update(f, entity, ref aiContext);

			if (!HasRequiredComponents(f, entity))
				return;
            
			int ownTeamId = GameplayUtilities.GetPlayerTeamID(f, entity);

			EntityRef closestEnemy = EntityRef.None;
			FP closestDistance = FP.MaxValue;
            
			// Team info holds all entities (characters) in that team
			var filter = f.Filter<TeamInfo>();
			while (filter.Next(out var e, out var teamInfo))
			{
				if (teamInfo.TeamID != ownTeamId)
				{
					var teamMemberList = f.ResolveList(teamInfo.TeamMember);
					foreach (var member in teamMemberList)
					{
						FP distance = GameplayUtilities.DistanceBetween2Entities(f, entity, member);
						if (distance <= closestDistance && GameplayUtilities.IsAlive(f, member))
						{
							closestDistance = distance;
							closestEnemy = member;
						}
					}
				}
			}
            
			if (!closestEnemy.IsValid)
				return;
            
			var controller = f.Unsafe.GetPointer<BotController>(entity);
			controller->targetRef = closestEnemy;
		}
	}
}
