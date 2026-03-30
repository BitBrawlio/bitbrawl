using System.Collections.Generic;
using Photon.Deterministic;
using System.Linq;

namespace Quantum
{
    public static class GameplayUtilities
    {
        #region PlayerSelect

        static unsafe int GetPlayerCount(Frame f)
        {
            int playerCount = 0;

            var filter = f.Filter<RoomCharacterSelect, PlayerLink>();
            while (filter.NextUnsafe(out var targetEntity, out var character, out var link))
            {
                playerCount++;
            }
            return playerCount;
        }

        public static bool IsRoomFull(Frame f)
        {
            return GetPlayerCount(f) >= f.RuntimeConfig.MaxPlayerCharacters;
        }

        #endregion

        #region Character

        public static bool IsAlive(Frame f, EntityRef entity)
        {
            return !f.Has<DeathTag>(entity);
        }

        public static unsafe FP DistanceBetween2Entities(Frame f, EntityRef entity1, EntityRef entity2)
        {
            return FPVector2.Distance(f.Unsafe.GetPointer<Transform2D>(entity1)->Position, f.Unsafe.GetPointer<Transform2D>(entity2)->Position);
        }

        public static bool IsInputBlocked(Frame f, EntityRef entity)
        {
            return f.Has<InputBlocked>(entity) || f.Has<KnockbackInputBlockDuration>(entity) || f.Has<DeathTag>(entity);
        }
        
        public static unsafe void DisablePhysicsBody(Frame f, EntityRef entity)
        {
            if (!f.Unsafe.TryGetPointer<PhysicsBody2D>(entity, out var physicsBody))
                return;
            
            physicsBody->Velocity = FPVector2.Zero;
            physicsBody->Enabled = false;
        }
        
        public static unsafe void EnablePhysicsBody(Frame f, EntityRef entity, FPVector2 velocity)
        {
            if (!f.Unsafe.TryGetPointer<PhysicsBody2D>(entity, out var physicsBody))
                return;
            
            physicsBody->Velocity = velocity;
            physicsBody->Enabled = true;
        }

        public static FP GetRotation(Frame f, EntityRef entity)
        {
            if (f.TryGet<ViewRotation>(entity, out var rotation))
            {
                return rotation.currentRotation;
            }
            return FP._0;
        }

        public static unsafe void SetRotation(Frame f, EntityRef entity, FP rotation)
        {
            if ( f.Unsafe.TryGetPointer<ViewRotation>(entity, out var viewRotation))
            {
                viewRotation->currentRotation = rotation;
            }
        }

        public static unsafe void SetInActionable(Frame f, EntityRef entity, FP duration)
        {
            var modifiersFlag = StateActionFlag.Movement;
            modifiersFlag |= StateActionFlag.Flip;
            modifiersFlag |= StateActionFlag.Grab;
            modifiersFlag |= StateActionFlag.Dash;
            modifiersFlag |= StateActionFlag.LightAtk;
            modifiersFlag |= StateActionFlag.RightAtk;
            modifiersFlag |= StateActionFlag.SpecialAtk;

            f.Signals.OnApplyModifiersDuration(entity, modifiersFlag, duration);
        }
        
        #endregion

        #region Map
        
        public static unsafe bool IsOnStage(Frame f, EntityRef entity)
        {
            if (!f.Has<Transform2D>(entity))
                return false;
            
            Transform2D transform = f.Get<Transform2D>(entity);
            
            return transform.Position.X > GetMostLeftPosition(f)
                   && 
                   transform.Position.X < GetMostRightPosition(f);
        }
        
        public static unsafe bool IsOnStageWithMargin(Frame f, EntityRef entity)
        {
            if (!f.Has<Transform2D>(entity))
                return true;

            FP margin = FP._3;
            
            Transform2D transform = f.Get<Transform2D>(entity);
            
            return transform.Position.X > GetMostLeftPosition(f) + margin
                   && 
                   transform.Position.X < GetMostRightPosition(f) - margin;
        }

        public static unsafe bool IsBetweenPlatforms(Frame f, EntityRef entity)
        {
            if (!IsOnStage(f, entity))
                return false;
            
            Transform2D transform = f.Get<Transform2D>(entity);

            bool between = true;
            foreach (var platform in f.RuntimeConfig.Platforms)
            {
                // Once we found one position "on" a platform it means we're not in between
                if (transform.Position.X >= platform.LeftPosition && transform.Position.X <= platform.RightPosition)
                    between = false;
            }

            return between;
        }
        
        public static unsafe bool IsOnPlatform(Frame f, EntityRef entity)
        {
            Transform2D transform = f.Get<Transform2D>(entity);
            
            bool onPlatform = false;
            foreach (var platform in f.RuntimeConfig.Platforms)
            {
                if (transform.Position.X >= platform.LeftPosition && 
                    transform.Position.X <= platform.RightPosition)
                    onPlatform = true;
            }
            
            return onPlatform;
        }
        
        public static unsafe bool IsOnPlatformWithMargin(Frame f, EntityRef entity)
        {
            Transform2D transform = f.Get<Transform2D>(entity);

            FP margin = FP._2;
            bool onPlatform = false;
            foreach (var platform in f.RuntimeConfig.Platforms)
            {
                if (transform.Position.X >= platform.LeftPosition + margin && 
                    transform.Position.X <= platform.RightPosition - margin)
                    onPlatform = true;
            }

            return onPlatform;
        }
        

        private static unsafe FP GetMostLeftPosition(Frame f)
        {
            FP returnValue = FP.MaxValue;

            foreach (var platform in f.RuntimeConfig.Platforms)
            {
                if (platform.LeftPosition <= returnValue)
                    returnValue = platform.LeftPosition;
            }
            
            return returnValue;
        }

        private static unsafe FP GetMostRightPosition(Frame f)
        {
            FP returnValue = FP.MinValue;

            foreach (var platform in f.RuntimeConfig.Platforms)
            {
                if (platform.RightPosition >= returnValue)
                    returnValue = platform.RightPosition;
            }
            
            return returnValue;
        }    
        
        public static unsafe bool IsMultiplePlatformMap(Frame f)
        {
            return f.RuntimeConfig.Platforms.Count > 1;
        }
        
        #endregion
        
        #region Score
        
        public static unsafe GameScoreResult* GetGameScore(Frame f, bool afterEndGame = false)
        {
            var GameScoreFilter = f.Filter<GameScoreResult>();
            while (GameScoreFilter.NextUnsafe(out var gameEntity, out var gameScore))
            {
                if (afterEndGame)
                {
                    return gameScore;
                }
                else
                {
                    return UpdateTeamScore(f, gameScore);
                }
            }
            var scoreEntity = f.Create();
            var score = new GameScoreResult();
            f.Add(scoreEntity, score);
            return UpdateTeamScore(f, f.Unsafe.GetPointer<GameScoreResult>(scoreEntity));
        }

        static unsafe GameScoreResult* UpdateTeamScore(Frame f, GameScoreResult* gameScore)
        {
            var TeamComponent = f.Filter<TeamInfo>();
            int teamWinner = 0;
            List<int> drawTeam = new List<int>();
            int winnerLives = 0;
            int winnerDamage = 0;
            while (TeamComponent.NextUnsafe(out var teamEntity, out var teamInfo)) 
            {
                var TeamComponentList = f.ResolveList(teamInfo->TeamMember);
                int dealthDamage = 0;
                int lives = 0;
                foreach (var teamMemberEntity in TeamComponentList)
                {
                    dealthDamage += f.Get<DamageStats>(teamMemberEntity).DealthDamage;
                    lives += f.Get<Lives>(teamMemberEntity).Current;
                }

                var data = new TeamScore
                {
                    TeamEntity = teamEntity,
                    DealthDamage = dealthDamage,
                    Lives = lives,
                    IsWinner = false
                };

                if (data.Lives > winnerLives)
                {
                    teamWinner = teamInfo->TeamID;
                    winnerDamage = data.DealthDamage;
                    winnerLives = data.Lives;
                    drawTeam.Clear();
                    drawTeam.Add(teamWinner);
                }
                else if (data.DealthDamage > winnerDamage)
                {
                    teamWinner = teamInfo->TeamID;
                    winnerDamage = data.DealthDamage;
                    winnerLives = data.Lives;
                    drawTeam.Clear();
                    drawTeam.Add(teamWinner);
                }
                else if (data.Lives == winnerLives && data.DealthDamage == winnerDamage)
                {
                    drawTeam.Add(teamInfo->TeamID);
                }
                gameScore->TeamsScore[teamInfo->TeamID] = data;
            }
            if (drawTeam.Count == 1)
            {
                gameScore->TeamsScore[teamWinner].IsWinner = true;
            }
            return gameScore;
        }

        #endregion

        #region Layer

        static string GetPlayerLayerName(Frame f, EntityRef entity)
        {
            return f.RuntimeConfig.PlayerMask[GetPlayerTeamID(f, entity)];
        }

        public static int GetPlayerLayerIndex(Frame f, EntityRef entity)
        {
            return f.Layers.GetLayerIndex(GetPlayerLayerName(f, entity));
        }

        static string GetProjectileLayerName(Frame f, EntityRef caster)
        {
            return f.RuntimeConfig.ProjectileMask[GetPlayerTeamID(f, caster)];
        }

        public static int GetProjectileLayerIndex(Frame f, EntityRef caster)
        {
            return f.Layers.GetLayerIndex(GetProjectileLayerName(f, caster));
        }

        static string GetPlayerIgnoreLayerName(Frame f, EntityRef entity)
        {
            return f.RuntimeConfig.PlayerIgnoreDynamicPlatformsMask[GetPlayerTeamID(f, entity)];
        }

        public static int GetPlayerIgnoreLayerIndex(Frame f, EntityRef entity)
        {
            return f.Layers.GetLayerIndex(GetPlayerIgnoreLayerName(f, entity));
        }

        public static int GetPlayerLayerHitMaskIndex(Frame f, EntityRef entity)
        {
            string[] layerList = new string[7];
            int playerTeam = GetPlayerTeamID(f, entity);
            layerList[0] = f.RuntimeConfig.DefaultPlayerMask;
            var index = 1;
            for (var i = 0; i < f.RuntimeConfig.PlayerMask.Length; i++)
            {
                if (i != playerTeam)
                {
                    layerList[index] = f.RuntimeConfig.PlayerMask[i];
                    index++;
                }
            }
            for (var i = 0; i < f.RuntimeConfig.PlayerIgnoreDynamicPlatformsMask.Length; i++)
            {
                if (i != playerTeam)
                {
                    layerList[index] = f.RuntimeConfig.PlayerIgnoreDynamicPlatformsMask[i];
                    index++;
                }
            }
            return f.Layers.GetLayerMask(layerList);
        }

        public static int GetAllPlayerLayerMaskIndex(Frame f)
        {
            string[] layerList = new string[9];
            layerList[0] = f.RuntimeConfig.DefaultPlayerMask;
            var index = 1;
            for (var i = 0; i < f.RuntimeConfig.PlayerMask.Length; i++)
            {
                layerList[index] = f.RuntimeConfig.PlayerMask[i];
                index++;
            }
            for (var i = 0; i < f.RuntimeConfig.PlayerIgnoreDynamicPlatformsMask.Length; i++)
            {
                layerList[index] = f.RuntimeConfig.PlayerIgnoreDynamicPlatformsMask[i];
                index++;
            }
            return f.Layers.GetLayerMask(layerList);
        }

        public static bool IsLayerIgnoreDynamicMask(Frame f, int currentLayer)
        {
            foreach (var layer in f.RuntimeConfig.PlayerIgnoreDynamicPlatformsMask)
            {
                if (currentLayer == f.Layers.GetLayerIndex(layer))
                {
                    return true;
                }
            }
            return false;
        }

        #endregion

        #region Team

        public static bool IsSameTeam(Frame f, EntityRef entity1, EntityRef entity2)
        {
            var TeamComponent = f.Filter<TeamInfo>();
            while (TeamComponent.Next(out var teamEntity, out var teamInfo))
            {
                var TeamComponentList = f.ResolveList(teamInfo.TeamMember);
                if (TeamComponentList.Contains(entity1))
                {
                    return TeamComponentList.Contains(entity2);
                }
            }
            return false;
        }

        public static unsafe bool GetIsTeamLost(Frame f, EntityRef entity)
        {
            if (f.ComponentCount<TeamInfo>() <= 1)
            {
                return false;
            }
            var TeamComponent = f.Filter<TeamInfo>();
            bool teamLost = false;
            bool allTeamSurvive = true;
            while (TeamComponent.Next(out var teamEntity, out var teamInfo))
            {
                var TeamComponentList = f.ResolveList(teamInfo.TeamMember);
                if (teamInfo.DieCount + teamInfo.DisconnectedCount >= TeamComponentList.Count)
                {
                    allTeamSurvive = false;
                    if (TeamComponentList.Contains(entity))
                        teamLost = true;
                }
            }
            if (allTeamSurvive)
            {
                var gameScore = GetGameScore(f, true);
                for (int i = 0; i < gameScore->TeamsScore.Length; i++)
                {
                    f.Unsafe.TryGetPointer<TeamInfo>(gameScore->TeamsScore[i].TeamEntity, out var teamInfo);
                    var TeamComponentList = f.ResolveList(teamInfo->TeamMember);
                    if (TeamComponentList.Contains(entity))
                    {
                        teamLost = !gameScore->TeamsScore[i].IsWinner;
                        break;
                    }
                }
            }
            return teamLost;
        }
        
        public static int GetPlayerTeamID(Frame f, EntityRef entity)
        {
            var TeamComponent = f.Filter<TeamInfo>();
            while (TeamComponent.Next(out var teamEntity, out var teamInfo))
            {
                var TeamComponentList = f.ResolveList(teamInfo.TeamMember);
                if (TeamComponentList.Contains(entity))
                {
                    return teamInfo.TeamID;
                }
            }
            return -1;
        }

        public static int GetPlayerTeamMemberID(Frame f, EntityRef entity)
        {
            var TeamComponent = f.Filter<TeamInfo>();
            while (TeamComponent.Next(out var teamEntity, out var teamInfo))
            {
                var TeamComponentList = f.ResolveList(teamInfo.TeamMember);
                if (TeamComponentList.Contains(entity))
                {
                    int count = 0;
                    foreach (var member in TeamComponentList)
                    {
                        if (member == entity)
                        {
                            return count;
                        }
                        count++;
                    }
                }
            }
            return -1;
        }

        public static int AddToAnyAvailableTeam(Frame f, EntityRef entity)
        {
            int team = 0;
            int teamID = 0;
            bool foundTeam = false;
            var gameMode = f.FindAsset<GameModeContainer>(f.RuntimeConfig.GameModeContainer.Id).GameMode;
            var TeamComponent = f.Filter<TeamInfo>();
            for (var i = 0; i < gameMode[f.RuntimeConfig.GameMode].teamCount; i++)
            {
                var tempTeam = i;
                while (TeamComponent.Next(out var teamEntity, out var teamInfo))
                {
                    if (teamInfo.TeamID == tempTeam)
                    {
                        var TeamComponentList = f.ResolveList(teamInfo.TeamMember);
                        if (TeamComponentList.Count < gameMode[f.RuntimeConfig.GameMode].teamMemberCount)
                        {
                            teamID = TeamComponentList.Count;
                            foundTeam = true;
                            TeamComponentList.Add(entity);
                            team = tempTeam;
                        }
                        else
                        {
                            team++;
                        }
                        break;
                    }
                }
                if (foundTeam)
                {
                    break;
                }
            }
            if (!foundTeam)
            {
                var entityTeamComponent = f.Create();
                TeamInfo teamInfo = new TeamInfo
                {
                    TeamID = team,
                    TeamMember = f.AllocateList<EntityRef>()
                };
                var TeamComponentList = f.ResolveList(teamInfo.TeamMember);
                TeamComponentList.Add(entity);
                f.Add(entityTeamComponent, teamInfo);
            }

            return (team * 10) + teamID;
        }

        public static unsafe int AddToExistOrCreateTeam(Frame f, EntityRef entity, int teamID, int prevTeamID = -1)
        {
            int team = teamID;
            int teamMember = 0;
            bool foundTeam = false;
            var gameMode = f.FindAsset<GameModeContainer>(f.RuntimeConfig.GameModeContainer.Id).GameMode;
            var TeamComponent = f.Filter<TeamInfo>();

            while (TeamComponent.NextUnsafe(out var teamEntity, out var teamInfo))
            {
                if (teamInfo->TeamID == teamID)
                {
                    foundTeam = true;
                    var TeamComponentList = f.ResolveList(teamInfo->TeamMember);
                    if (TeamComponentList.Count < gameMode[f.RuntimeConfig.GameMode].teamMemberCount)
                    {
                        teamMember = TeamComponentList.Count;
                        TeamComponentList.Add(entity);
                    }
                    break;
                }
            }
            if (!foundTeam)
            {
                var entityTeamComponent = f.Create();
                TeamInfo teamInfo = new TeamInfo
                {
                    TeamID = team,
                    TeamMember = f.AllocateList<EntityRef>(),
                    DieCount = 0
                };
                var TeamComponentList = f.ResolveList(teamInfo.TeamMember);
                TeamComponentList.Add(entity);
                f.Add(entityTeamComponent, teamInfo);
                foundTeam = true;
            }
            if (foundTeam)
                return (team * 10) + teamMember;
            else
                return prevTeamID;
        }

        public static unsafe bool RemoveFromTeam(Frame f, EntityRef entity)
        {
            var TeamComponent = f.Filter<TeamInfo>();
            while (TeamComponent.NextUnsafe(out var teamEntity, out var teamInfo))
            {
                var TeamComponentList = f.ResolveList(teamInfo->TeamMember);
                if (TeamComponentList.Contains(entity))
                {
                    TeamComponentList.Remove(entity);
                    int memberID = 0;
                    foreach (var teamMemberEntity in TeamComponentList)
                    {
                        if (f.TryGetPointer<RoomCharacterSelect>(teamMemberEntity, out var characterSelect))
                        {
                            characterSelect->TeamIndex = (teamInfo->TeamID * 10) + memberID;
                            memberID++;
                        }
                    }
                    return true;
                }
            }
            return false;
        }

        public static unsafe void DestroyAllTeam(Frame f)
        {
            var TeamComponent = f.Filter<TeamInfo>();
            while (TeamComponent.NextUnsafe(out var teamEntity, out var teamInfo))
            {
                f.Destroy(teamEntity);
            }
        }
        
        #endregion
    }
}
