using System.Collections.Generic;
using Photon.Deterministic;

namespace Quantum
{
    partial class RuntimeConfig
    {
        // Generic
        public int TimeScale;
        
        // Game Room
        public int GameMode;
        public int MaxPlayers;
        public int MaxPlayerCharacters;

        public FP CharacterSelectTimer;
        public FP AllPlayersReadyTimer;
        public FP RoomTimer;
        public FP PrepareGameTimer;
        public FP RoundGameTimerDefault;
        public FP RoundGameTimer;
        public FP EndGameTimer;
        public bool IsBotMatch;
        public bool IsTournamentMatch;
        
        // Timers
        public FP DeathTimerInZone;
        public FP SpawnTimer;
        public FP HitStopTime;
         
        // Bot
        public AssetRefHFSMRoot HFSMAssets;
        public AssetRefAIBlackboardInitializer BlackboardInitializer;
        public AssetRefAIConfig AIConfig;
        
        // Containers
        public AssetRefLevelsContainer Levels;
        public AssetRefCharactersContainer Characters;
        public AssetRefKnockbackDataContainer KnockbackDataContainer;
        public AssetRefGameModeContainer GameModeContainer;

        // Layers
        public string SlidingPlatformTag;
        public string DescentPlatformTriggerTag;
        public string DeadZoneTriggerTag;
        public string InsidePlatformTag;

        public string DefaultPlayerMask;
        public string IgnoreAllCollisionsMask;
        public string[] PlayerMask;
        public string[] PlayerIgnoreDynamicPlatformsMask;
        public string[] ProjectileMask;

        // Collider related map data (calculated after map changed so not serialized)
        public List<MapPlatformInfo> Platforms = new List<MapPlatformInfo>();
        
        partial void SerializeUserData(BitStream stream)
        {
            stream.Serialize(ref DeathTimerInZone);
            stream.Serialize(ref SpawnTimer);
            stream.Serialize(ref GameMode);
            stream.Serialize(ref MaxPlayers);
            stream.Serialize(ref MaxPlayerCharacters);
            stream.Serialize(ref TimeScale);
            stream.Serialize(ref AllPlayersReadyTimer);
            stream.Serialize(ref RoomTimer);
            stream.Serialize(ref Levels);
            stream.Serialize(ref Characters);
            stream.Serialize(ref CharacterSelectTimer);
            stream.Serialize(ref PrepareGameTimer);
            stream.Serialize(ref RoundGameTimerDefault);
            stream.Serialize(ref RoundGameTimer);
            stream.Serialize(ref EndGameTimer);
            stream.Serialize(ref HitStopTime);
            stream.Serialize(ref DefaultPlayerMask);
            stream.Serialize(ref SlidingPlatformTag);
            stream.Serialize(ref DeadZoneTriggerTag);
            stream.Serialize(ref KnockbackDataContainer);
            stream.Serialize(ref DescentPlatformTriggerTag);
            stream.Serialize(ref InsidePlatformTag);
            stream.Serialize(ref IgnoreAllCollisionsMask);
            stream.Serialize(ref IsBotMatch);
            stream.Serialize(ref IsTournamentMatch);
            stream.Serialize(ref HFSMAssets);
            stream.Serialize(ref BlackboardInitializer);
            stream.Serialize(ref AIConfig);
            stream.Serialize(ref GameModeContainer);
            stream.SerializeArrayLength(ref PlayerMask);
            for (int i = 0; i < PlayerMask.Length; i++)
            {
                stream.Serialize(ref PlayerMask[i]);
            }
            stream.SerializeArrayLength(ref ProjectileMask);
            for (int i = 0; i < ProjectileMask.Length; i++)
            {
                stream.Serialize(ref ProjectileMask[i]);
            }
            stream.SerializeArrayLength(ref PlayerIgnoreDynamicPlatformsMask);
            for (int i = 0; i < PlayerIgnoreDynamicPlatformsMask.Length; i++)
            {
                stream.Serialize(ref PlayerIgnoreDynamicPlatformsMask[i]);
            }
        }
    }
    
    public struct MapPlatformInfo
    {
        public FP LeftPosition;
        public FP RightPosition;
        public FP TopPosition;

        public MapPlatformInfo(FP left, FP right, FP top)
        {
            LeftPosition = left;
            RightPosition = right;
            TopPosition = top;
        }
    }
}