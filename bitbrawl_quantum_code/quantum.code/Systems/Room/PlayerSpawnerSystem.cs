using System.Linq;

namespace Quantum.Systems.Room
{
    public unsafe class PlayerSpawnerSystem : SystemSignalsOnly, ISignalOnPlayerSpawn
    {
        /**
         * Spawns the player based on the selected index in the room, this will match the index of the character on the container and prototype linked to it
         * Sets up all the components required for either systems, or are linking data to the character
         */
        public void OnPlayerSpawn(Frame f, PlayerRef player, int selectedCharacterIndex, int teamIndex, int indexPlayer, EntityRef prevEntity, QBoolean isBot)
        {
            // Find the character container (containing all characters in the game)
            var charactersContainer = f.FindAsset<CharactersContainer>(f.RuntimeConfig.Characters.Id);
            
            // Find the character prototype by using the index (0 based)
            var prototype = f.FindAsset<EntityPrototype>(charactersContainer.Characters[selectedCharacterIndex].Prefab.Id);
            
            // PlayerData also in the container and will be linked with the PlayerInitData component we'll set on the character
            var playerData = f.FindAsset<PlayerData>(charactersContainer.Characters[selectedCharacterIndex].Data.Id);
            
            // Find the current map in the levels container (should be named map container)
            var levelsContainer = f.FindAsset<LevelsContainer>(f.RuntimeConfig.Levels.Id);
            var currentMap = levelsContainer.Levels[f.Global->LevelIndex];
            var spawnData = currentMap.SpawnDatas[indexPlayer];
            Log.Warn("indexPlayer " + indexPlayer + " & Asset "+ f.FindAsset<PlayerData>(charactersContainer.Characters[selectedCharacterIndex].Data.Id).Path.ToString() + " & Team Index " + teamIndex.ToString());
            // Create the prototype 
            var entity = f.Create(prototype);
            var playerLink = new PlayerLink { Player = player };

            // Set the position of the character
            f.Unsafe.TryGetPointer<Transform2D>(entity, out var transform);
            transform->Position = spawnData.Position;
            
            // Gravity scale is required in order to properly set the 
            f.Unsafe.TryGetPointer<PhysicsBody2D>(entity, out var physicsBody);

            // Setup the entity with all the components linked for further reference and for logic
            f.Add(entity, playerLink);
            f.Add(entity, new SelectedCharacter { Value = (CharacterType)selectedCharacterIndex });
            f.Add(entity, new PlayerInitData { Value = playerData });
            f.Add(entity, new SourceGravityScale { Value = physicsBody->GravityScale });
            f.Add(entity, new Health { Current = playerData.Health.Health });
            f.Add(entity, new DeathPercentage());
            f.Add(entity, new Lives { Current = playerData.Health.Lives });
            f.Add(entity, new DamageStats());
            f.Add(entity, new ModifiersPool());
            f.Add(entity, new PlayerStatus());
            f.Add(entity, new InputBlocked());
            f.Add(entity, new ViewRotation());

            // Setup animator
            var triggeredBehaviours = f.AllocateList<AssetGuid>(32);
            var customAnimator = f.Unsafe.GetPointer<CustomAnimator>(entity);
            customAnimator->TriggeredStateBehaviours = triggeredBehaviours;
           
            // Add BotController for the Bot players as a "mark" component and to save some generic information
            if (isBot)
            {
                var controller = new BotController { botID = player };
                f.Add(entity, controller);
                
                HFSMHelper.SetupHFSM(f, entity, f.RuntimeConfig.HFSMAssets);
            }
            
            // Setup the teams
            var TeamComponent = f.Filter<TeamInfo>();
            while (TeamComponent.NextUnsafe(out var teamEntity, out var teamInfo))
            {
                bool foundMember = false;
                var TeamComponentList = f.ResolveList(teamInfo->TeamMember);
                foreach (var teamMemberEntity in TeamComponentList)
                {
                    if (teamMemberEntity == prevEntity)
                    {
                        foundMember = true;
                        break;
                    }
                }
                if (foundMember)
                {
                    TeamComponentList.Remove(prevEntity);
                    TeamComponentList.Add(entity);
                    break;
                }
            }
            
            // TeamInfo 
            foreach (var info in f.Unsafe.GetComponentBlockIterator<TeamInfo>())
            {
                var TeamComponentLists = f.ResolveList(info.Component->TeamMember);
                if (TeamComponentLists.Contains(entity))
                {
                    int playerIndexNew = indexPlayer;
                    if (playerIndexNew > 1)
                        playerIndexNew -= 2;
                    
                    switch (f.RuntimeConfig.GameMode)
                    {
                        // FFA
                        case 0:
                            spawnData = currentMap.SpawnDatas[info.Component->TeamID];
                            transform->Position = spawnData.Position;
                            f.Add(entity, new FlipDirection { IsFaceRight = spawnData.IsFaceRight });
                            break;
                        
                        // Team
                        case 1:
                        {
                                TwoVsTwoSpawnData twoVsTwoSpawnData = currentMap.TwoVsTwoSpawnData;
                                
                                if(teamIndex.ToString() == "0")
                                {
                                    transform->Position = twoVsTwoSpawnData.TeamA[0].Position;
                                    f.Add(entity, new FlipDirection { IsFaceRight = twoVsTwoSpawnData.TeamA[0].IsFaceRight });
                                }
                                else if (teamIndex.ToString() == "1")
                                {
                                    transform->Position = twoVsTwoSpawnData.TeamA[1].Position;
                                    f.Add(entity, new FlipDirection { IsFaceRight = twoVsTwoSpawnData.TeamA[1].IsFaceRight });
                                }
                                else if (teamIndex.ToString() == "10")
                                {
                                    transform->Position = twoVsTwoSpawnData.TeamB[0].Position;
                                    f.Add(entity, new FlipDirection { IsFaceRight = twoVsTwoSpawnData.TeamB[0].IsFaceRight });
                                }
                                else if (teamIndex.ToString() == "11")
                                {
                                    transform->Position = twoVsTwoSpawnData.TeamB[1].Position;
                                    f.Add(entity, new FlipDirection { IsFaceRight = twoVsTwoSpawnData.TeamB[1].IsFaceRight });
                                }
                                break;
                        }
                        // Default (FFA)
                        default:
                            spawnData = currentMap.SpawnDatas[info.Component->TeamID];
                            transform->Position = spawnData.Position;
                            f.Add(entity, new FlipDirection { IsFaceRight = spawnData.IsFaceRight });
                            break;
                    }
                }
            }

            // Component added for respawns
            f.Add(entity, new SpawnPosition { Position = spawnData.Position });
            
            // Set the collider layer
            f.Unsafe.TryGetPointer<PhysicsCollider2D>(entity, out var collider);
            collider->Layer = GameplayUtilities.GetPlayerLayerIndex(f, entity);
        }
    }
}