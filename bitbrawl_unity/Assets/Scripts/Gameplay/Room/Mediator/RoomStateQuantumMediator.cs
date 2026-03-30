using System;
using System.Collections.Generic;
using System.Linq;
using Quantum;
using Quantum.Commands.Room;
using Photon.Deterministic;
using UniRx;
using Zenject;

namespace Gameplay.Room.Mediator
{
    public class RoomStateQuantumMediator : IInitializable, IDisposable, IRoomUIQuantumMediator
    {
        private ReactiveDictionary<PlayerRef, int> _activePlayers;

        private ReactiveCollection<PlayerRef> _activeSpectators;

        private IRoomCallbacksObserver _callbacksObserver;

        private List<PlayerRef> botList;
        public void Dispose()
        {
            QuantumCallback.UnsubscribeListener(this);
            QuantumEvent.UnsubscribeListener(this);
            _callbacksObserver = null;
            _activePlayers.Clear();
            _activeSpectators.Clear();
        }

        public void Initialize()
        {
            _activePlayers = new ReactiveDictionary<PlayerRef, int>();
            _activeSpectators = new ReactiveCollection<PlayerRef>();
            QuantumCallback.Subscribe<CallbackUpdateView>(this, UpdateView);
            QuantumCallback.Subscribe<CallbackGameDestroyed>(this, OnGameDestroyed);
            QuantumEvent.Subscribe<EventRoomPlayerJoined>(this, OnPlayerJoined);
            QuantumEvent.Subscribe<EventRoomPlayerLeft>(this, OnPlayerLeft);
            QuantumEvent.Subscribe<EventRoomAllPlayersReady>(this, OnAllPlayersReady);
            QuantumEvent.Subscribe<EventRoomTimerStarted>(this, OnRoomTimerStarted);
            QuantumEvent.Subscribe<EventRoomTimerInterrupted>(this, OnRoomTimerInterrupted);
            QuantumEvent.Subscribe<EventRoomTimerExpired>(this, OnRoomTimerExpired);
            QuantumEvent.Subscribe<EventRoomSpectatorJoined>(this, OnRoomSpectatorJoined);
            QuantumEvent.Subscribe<EventCharacterSelectTimerExpired>(this, OnCharacterSelectTimerExpired);
            botList = new List<PlayerRef>();
        }

        public IReadOnlyReactiveDictionary<PlayerRef, int> ActivePlayers => _activePlayers;

        public void SetObserver(IRoomCallbacksObserver listener)
        {
            _callbacksObserver = listener;
        }

        public void UpdateSelectedIndex(PlayerRef player, int characterIndex, int teamIndex, bool isReady)
        {
            var command = new SelectCharacterUpdateCommand
            {
                Player = player,
                IndexPlayer = characterIndex,
                IndexTeam = teamIndex,
                IsReady = isReady
            };

            QuantumRunner.Default.Game.SendCommand(command);
        }

        private void OnGameDestroyed(CallbackGameDestroyed callback)
        {
            _activePlayers.Clear();
            _callbacksObserver = null;
        }

        private void OnPlayerJoined(EventRoomPlayerJoined callback)
        {
            
        }

        private void OnPlayerLeft(EventRoomPlayerLeft callback)
        {
            _activePlayers.Remove(callback.Player);
            _activeSpectators.Remove(callback.Player);
            _callbacksObserver?.OnPlayerLeft(callback.Player, callback.isBot);
        }

        private void OnAllPlayersReady(EventRoomAllPlayersReady callback)
        {
            _callbacksObserver?.OnAllPlayersReady();
        }

        private void OnRoomTimerStarted(EventRoomTimerStarted callback)
        {
            _callbacksObserver?.OnTimerStarted(callback.Time);
        }

        private void OnRoomTimerExpired(EventRoomTimerExpired callback)
        {
            _activePlayers.Clear();
            _callbacksObserver?.OnTimerExpired();
        }

        private void OnRoomTimerInterrupted(EventRoomTimerInterrupted callback)
        {
        }

        private void OnRoomSpectatorJoined(EventRoomSpectatorJoined callback)
        {
            if (!_activeSpectators.Contains(callback.Player))
            {
                _activeSpectators.Add(callback.Player);
                _callbacksObserver?.OnSpectatorUpdate(_activeSpectators.Count);
            }
        }

        private void OnCharacterSelectTimerExpired(EventCharacterSelectTimerExpired callback)
        {
            _callbacksObserver?.OnCharacterSelectExpired();
        }

        private void UpdateView(CallbackUpdateView result)
        {
            var frame = result.Game.Frames.Verified;
            var charSelectFilter = frame.Filter<RoomCharacterSelect, PlayerLink>();

            List<PlayerRef> existingPlayerRef = new List<PlayerRef>();
            while (charSelectFilter.Next(out var entity, out var characterSelect, out var link))
            {
                existingPlayerRef.Add(link.Player);
                int selectionData = (characterSelect.TeamIndex * 100) + characterSelect.SelectedIndex;
                bool isBot = frame.Has<BotController>(entity);
                if (isBot != botList.Contains(link.Player))
                {
                    if (isBot) botList.Add(link.Player);
                    else botList.Remove(link.Player);
                }
                if (_activePlayers.ContainsKey(link.Player))
                {
                    _activePlayers[link.Player] = selectionData;
                    _callbacksObserver?.OnPlayerUpdate(link.Player, selectionData, characterSelect.IsReady, isBot);
                }
                else
                {
                    if (isBot) botList.Add(link.Player);
                    _activePlayers.Add(link.Player, selectionData);
                    _callbacksObserver?.OnPlayerJoined(link.Player, selectionData, isBot);
                }
            }

            int i = _activePlayers.Count;
            List<PlayerRef> keyList = _activePlayers.Keys.ToList();
            while (i > 0)
            {
                i--;
                if (!existingPlayerRef.Contains(keyList[i]))
                {
                    var tempPlayerRef = keyList[i];
                    _activePlayers.Remove(tempPlayerRef);
                    _callbacksObserver?.OnPlayerLeft(tempPlayerRef, botList.Contains(tempPlayerRef));
                    botList.Remove(tempPlayerRef);
                }
            }

            var roomTimerFilter = frame.Filter<RoomTimer>();

            while (roomTimerFilter.Next(out var entity, out var roomTimer))
                _callbacksObserver?.OnTimerUpdate(roomTimer.Timer);

            var roomSpectatorFilter = frame.Filter<RoomSpectator, PlayerLink>();
            //Log.Info("SpectatorCount " + _activeSpectators.Count);
            while (roomSpectatorFilter.Next(out var entity, out var roomSpectator, out var link))
            {
                if (!_activeSpectators.Contains(link.Player))
                {
                    _activeSpectators.Add(link.Player);
                    _callbacksObserver?.OnSpectatorUpdate(_activeSpectators.Count);
                }
            }
        }

        public void ManageBot(int teamIndex, int characterIndex, int playerIndex, bool isAdd)
        {
            var command = new ManageBotCommand
            {
                IndexTeam = teamIndex,
                IndexCharacter = characterIndex,
                IndexPlayer = playerIndex,
                IsAdd = isAdd
            };

            QuantumRunner.Default.Game.SendCommand(command);
        }
    }
}