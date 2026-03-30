namespace Quantum
{
	public static class AIConstants
	{
		// Events
		public const string EVENT_ON_RETURN = "OnReturn";		
		public const string EVENT_ON_RETURN_COMPLETED = "OnReturnCompleted";	
		public const string EVENT_ON_RANDOM = "OnRandom";	
		
		// Blackboard
		public const string BB_POSITION_TARGET = "PositionTarget";
		public const string BB_BETWEEN_PLATFORMS_TIMER = "BetweenPlatformsTimer";
		
		// AI Config
		public const string AIC_MAX_OFFSTAGE_TIME = "MaxOffstageTime";
		public const string AIC_MAX_BETWEEN_PLATFORMS_TIME = "MaxBetweenPlatformsTime";
		public const string AIC_APPROACH_DASH_CHANCE = "ApproachDashChance";
		public const string AIC_RETURN_DASH_CHANCE = "ReturnDashChance";
		public const string AIC_RANDOM_CHANCE = "RandomChance";
	}
}
	