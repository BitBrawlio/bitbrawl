using System.Collections.Generic;
using Quantum.Core.StateMachine;
using Quantum.Core.StateMachine.States;

namespace Quantum.Systems.MatchFSM.States
{
    public unsafe class EndGameStateSystem : BaseStateSystem, 
        ISignalOnRematchRequest, 
        ISignalOnRematchCancelled,
        ISignalOnPlayerDisconnected, 
        ISignalOnComponentAdded<WaitingForRematch>
    {
        /**
         * When EndGame system is active we'll calculate match results for unity side and queue rematch for bots
         */
        public override void OnEnabled(Frame f)
        {
            // Container for our match results on match end
            var matchResult = new MatchResultData();
            
            var filter = f.Filter<PlayerLink, DamageStats, Lives, SelectedCharacter>();
            while (filter.Next(out var entity, out var playerLink, out var stats, out var lives, out var selectedCharacter))
            {
                // Create the match result information after each match
                matchResult.MatchResult[playerLink.Player._index - 1] = new PlayerResult
                {
                    Type = selectedCharacter.Value,
                    DealthDamage = stats.DealthDamage,
                    ReceiveDamage = stats.ReceiveDamage,
                    PlayerRef = playerLink.Player,
                    Lives = lives.Current,
                    IsBot = f.Has<BotController>(entity),
                    TeamID = GameplayUtilities.GetPlayerTeamID(f, entity),
                    TeamMemberID = GameplayUtilities.GetPlayerTeamMemberID(f, entity),
                    IsWinner = !GameplayUtilities.GetIsTeamLost(f, entity)
                };
                
                // When match is over we'll queue bots to be ready for rematch since they won't request it themselves as they are not real players
                if (f.Has<BotController>(entity))
                {
                    var waitRematchEntity = f.Create();
                    f.Add(waitRematchEntity, new WaitingForRematch { Player = playerLink.Player, IsBot = true});
                }
                
                // Remove the custom animator before destroying the entity, not sure why
                f.Remove<CustomAnimator>(entity);

                // When not already being destroyed, destroy pending now
                if (!f.DestroyPending(entity))
                {
                    f.Destroy(entity);
                }
            }
            
            // Inform Unity with our match results
            f.Events.MatchResult(matchResult);
        }
        
        /**
         * Requesting a rematch with the use of Unity UI button, it will send a quantum command handled by below method
         */
        public void OnRematchRequest(Frame f, PlayerRef player)
        {
            // We might have already performed the request for this player
            bool foundPlayer = false;
            var filter = f.Filter<WaitingForRematch>();
            while (filter.NextUnsafe(out var entity, out var waitingPlayer))
            {
                if (waitingPlayer->Player != player)
                    continue;
                
                foundPlayer = true;
                break;
            }
            
            // New request so create an entity for this player that tells us this player is waiting for a rematch
            if (!foundPlayer)
            {           
                var waitRematchEntity = f.Create();
                f.Add(waitRematchEntity, new WaitingForRematch { Player = player, IsBot = false});
            }

            f.Events.PlayerRequestedRematch(player, RematchRequestType.Requested);
        }

        public void OnRematchCancelled(Frame f, PlayerRef player)
        {
            var filter = f.Filter<WaitingForRematch>();

            while (filter.NextUnsafe(out var entity, out var waitingPlayer))
            {
                if (waitingPlayer->Player != player)
                    f.Destroy(entity);
            }

            f.Events.PlayerRequestedRematch(player, RematchRequestType.Canceled);
        }

        public void OnAdded(Frame f, EntityRef entity, WaitingForRematch* component)
        {
            if (f.ComponentCount<WaitingForRematch>() == f.RuntimeConfig.MaxPlayerCharacters)
                Rematch(f);
        }

        public void OnPlayerDisconnected(Frame f, PlayerRef player)
        {
            f.Events.PlayerLeftSession(player);
        }
        
        private static void Rematch(Frame f)
        {
            // Inform Unity for the rematch ready
            f.Events.RematchReady();
            
            // We need to know how many characters we have when re-selecting a random bot
            CharactersContainer characterContainer = f.FindAsset<CharactersContainer>(f.RuntimeConfig.Characters.Id);

            // Destroys all character entities and teams 
            GameplayUtilities.DestroyAllTeam(f);

            // We want to add the rematch players in the order they also started the first match
            List<WaitingForRematchOrdered> ordered = new List<WaitingForRematchOrdered>();
            var filter = f.Filter<WaitingForRematch>();
            while (filter.Next(out var entity, out var waitingForRematch))
            {
                ordered.Add(new WaitingForRematchOrdered(entity, waitingForRematch.Player, waitingForRematch.IsBot));
            }
            
            // Sort he players on their Player id so we are on the same spot as the first match
            ordered.Sort((x, y) => ((int)x.PlayerRef).CompareTo((int)y.PlayerRef));
            
            // Loop the ordered waiting for rematch entities and destroy them and give each player a room character entitiy
            foreach (var waitingForRematch in ordered)
            {
                // Save the information in waiting
                PlayerLink link = new PlayerLink { Player = waitingForRematch.PlayerRef };
                
                // Destroys the waiting for rematch entity, not the character entity
                f.Destroy(waitingForRematch.EntityRef);

                // Create the roomEntity
                var roomEntity = f.Create();
                var team = GameplayUtilities.AddToAnyAvailableTeam(f, roomEntity);
                
                RoomCharacterSelect characterSelect = new RoomCharacterSelect
                {
                    IsReady = waitingForRematch.IsBot,
                    SelectedIndex = waitingForRematch.IsBot ? f.Global->RngSession.Next(0, characterContainer.Characters.Length) : 0,
                    TeamIndex = team
                };

                f.Add(roomEntity, link);
                f.Add(roomEntity, characterSelect);
                
                if (waitingForRematch.IsBot)
                {
                    var newController = new BotController { botID = link.Player };
                    f.Add(roomEntity, newController);
                }
                
                f.AddOrRemove<ReadyPlayer>(roomEntity, waitingForRematch.IsBot);

                f.Signals.OnRoomPlayerJoined(link.Player, characterSelect.SelectedIndex, team);
            }
            
            GameStateMachine.SwitchState(f, MatchState.Room);
        }
        
        private struct WaitingForRematchOrdered
        {
            public EntityRef EntityRef;
            public PlayerRef PlayerRef;
            public bool IsBot;

            public WaitingForRematchOrdered(EntityRef entityRef, PlayerRef playerRef, bool isBot)
            {
                EntityRef = entityRef;
                PlayerRef = playerRef;
                IsBot = isBot;
            }
        }
    }
}