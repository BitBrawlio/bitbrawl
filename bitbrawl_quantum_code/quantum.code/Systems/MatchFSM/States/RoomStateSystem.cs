using Quantum.Core.StateMachine;
using Quantum.Core.StateMachine.States;

namespace Quantum.Systems.MatchFSM.States
{
    public unsafe class RoomStateSystem : BaseStateSystem, 
            ISignalOnRoomPlayerJoined, 
            ISignalOnRoomPlayerLeft,
            ISignalOnRoomTimerExpired, 
            ISignalOnAllPlayersReady, 
            ISignalOnPlayerDisconnected, 
            ISignalOnAllPlayersReadyTimerExpired, 
            ISignalOnCharacterSelectTimerExpired
    {
        public override void OnEnabled(Frame f)
        {
            f.Events.RoomStart();
            var characterSelectEntity = f.Create();
            f.Add(characterSelectEntity, new CharacterSelectTimer { Value = f.RuntimeConfig.CharacterSelectTimer });
        }

        public void OnRoomPlayerJoined(Frame f, PlayerRef player, int selectedIndex, int teamIndex)
        {
            int selectionData = (teamIndex * 100) + selectedIndex;
            f.Events.RoomPlayerJoined(player, selectionData);
        }

        public void OnRoomPlayerLeft(Frame f, EntityRef targetEntity, PlayerRef player, QBoolean isBot)
        {
            if (f.TryGetSingletonEntityRef<RoomTimer>(out var roomEntity))
            {
                f.Destroy(roomEntity);
                f.Events.RoomTimerInterrupted(InterruptReason.PlayerLeft);
            }

            f.Events.RoomPlayerLeft(player, isBot);
            var filter = f.Filter<WaitingBotToLeave>();
            while (filter.NextUnsafe(out var entity, out var waitingBot))
            {
                f.Signals.CreatePlayerEntity(waitingBot->waitingPlayer);
                f.Destroy(entity);
            }
        }

        public void OnPlayerDisconnected(Frame f, PlayerRef player)
        {
            if (f.RuntimeConfig.IsTournamentMatch)
            {
                return;
            }

            bool found = false;
            var filter = f.Filter<RoomCharacterSelect, PlayerLink>();

            while (filter.Next(out var entity, out var character, out var link))
            {
                if (link.Player == player)
                {
                    f.Destroy(entity);
                    found = true;
                    f.Signals.OnRoomPlayerLeft(entity, player, f.Has<BotController>(entity));
                }
            }

            if (!found)
            {
                var filter2 = f.Filter<RoomSpectator, PlayerLink>();

                while (filter2.Next(out var entity, out var spectator, out var link))
                {
                    if (link.Player == player)
                    {
                        f.Destroy(entity);
                        f.Signals.OnRoomPlayerLeft(entity, player, f.Has<BotController>(entity));
                    }
                }
            }
        }

        public void OnAllPlayersReady(Frame f)
        {
            if (f.TryGetSingletonEntityRef<CharacterSelectTimer>(out var entityRef))
            {
                f.Destroy(entityRef);
            }
            f.Add(f.Create(), new AllPlayersReadyTimer { Timer = f.RuntimeConfig.AllPlayersReadyTimer });
            f.Events.RoomAllPlayersReady();
        }

        public void OnAllPlayersReadyTimerExpired(Frame f)
        {
            f.Add(f.Create(), new RoomTimer { Timer = f.RuntimeConfig.RoomTimer });
            f.Events.RoomTimerStarted(f.RuntimeConfig.RoomTimer);
            f.Signals.OnMapChangeRequest();
        }

        public void OnRoomTimerExpired(Frame f)
        {
            f.Events.RoomTimerExpired();
            GameStateMachine.SwitchState(f, MatchState.Game);
        }

        public void OnCharacterSelectTimerExpired(Frame f)
        {
            f.Events.CharacterSelectTimerExpired();
        }

        public override void OnDisabled(Frame f)
        {
            var filter2 = f.Filter<RoomCharacterSelect, BotController>();

            while (filter2.NextUnsafe(out var targetEntity, out var character, out var controller))
            {
                f.Signals.OnPlayerSpawn(controller->botID, character->SelectedIndex, character->TeamIndex, controller->botID, targetEntity, true);
                f.Destroy(targetEntity);
            }

            var filter = f.Filter<RoomCharacterSelect, PlayerLink>();

            while (filter.NextUnsafe(out var targetEntity, out var character, out var link))
            {
                f.Signals.OnPlayerSpawn(link->Player, character->SelectedIndex, character->TeamIndex, link->Player._index - 1, targetEntity, false);
                f.Destroy(targetEntity);
            }
        }
    }
}