using System;
using System.Threading.Tasks;
using Core.Network.Interface;
using Cysharp.Threading.Tasks;
using Photon.Realtime;
using Quantum;
using UniRx;
using UnityEngine;

namespace Core.Network
{
    public class PublicRoomMatchmaker : IMatchmakerPublicRoom, IOnCreatedRoom, IOnCreateRoomFailed, IOnJoinedRoom,
        IOnJoinRoomFailed, IOnJoinRandomFailed, IOnLeftRoom, IOnPlayerEnteredRoom, IOnPlayerLeftRoom, IDisposable,
        IOnDisconnected
    {
        private byte MAX_PLAYERS = 2;
        private readonly INetworkCallbacksService _callbacksService;

        private readonly IMatchmaker _matchmaker;

        private ReactiveProperty<RoomJoinStatus> _roomJoinStatus;

        public PublicRoomMatchmaker(IMatchmaker matchmaker, INetworkCallbacksService callbacksService)
        {
            InMatchmakingQueue = new ReactiveProperty<bool>();
            MatchmakingQueueGameMode = new ReactiveProperty<int>();
            IsRoomClosed = new ReactiveProperty<bool>();

            _matchmaker = matchmaker;
            _callbacksService = callbacksService;

            _matchmaker.PublicRoomMatchmaker.Value = this;
            waitForQueue = new ReactiveProperty<bool>(false);
        }

        public void Dispose()
        {
            _callbacksService.RemoveCallbacks(this);
        }

        public IReactiveProperty<bool> InMatchmakingQueue { get; }
        public IReactiveProperty<int> MatchmakingQueueGameMode { get; }
        public IReactiveProperty<bool> IsRoomClosed { get; }

        public ReactiveProperty<bool> waitForQueue { get; }

        public async UniTask<RoomJoinStatus> JoinMatchmakingQueue(int gameMode = 0)
        {
            IsRoomClosed.Value = false;

            _roomJoinStatus = null;

            switch (gameMode)
            {
                case 0:
                    {
                        MAX_PLAYERS = 2;
                        break;
                    }
                case 1:
                case 2:
                    {
                        MAX_PLAYERS = 4;
                        break;
                    }
            }
            _matchmaker.IsBotMatch.Value = false;
            _matchmaker.IsTournamentMatch.Value = false;
            _matchmaker.GameMode.Value = gameMode;
            _matchmaker.IsLeavingRoom.Value = false;
            _matchmaker.IsMatchmaking.Value = true;
            _matchmaker.PlayerLeftRoomInMatchmaking.Value = false;

            ExitGames.Client.Photon.Hashtable customProperties = new ExitGames.Client.Photon.Hashtable();
            customProperties.Add("GameMode", gameMode);

            var joinRoomParams = new OpJoinRandomRoomParams
            {
                ExpectedMaxPlayers = MAX_PLAYERS, 
                ExpectedCustomRoomProperties = customProperties
            };

            var createRoomParams = new EnterRoomParams();

            var roomOptions = new RoomOptions
            {
                Plugins = _matchmaker.MatchmakerPlugins,
                MaxPlayers = MAX_PLAYERS,
                IsOpen = true,
                IsVisible = true,
                DeleteNullProperties = true,
                CustomRoomPropertiesForLobby = new string[1] { "GameMode" },
                CustomRoomProperties = customProperties
            };

            createRoomParams.RoomOptions = roomOptions;
            //Debug.Log("Jyo JoinMatchmakingQueue " + gameMode + " " + joinRoomParams.ExpectedCustomRoomProperties["GameMode"] + " " + roomOptions.CustomRoomProperties["GameMode"]);
            MatchmakingQueueGameMode.Value = gameMode;
            waitForQueue.Value = true;
            if (_matchmaker.Client.Value.OpJoinRandomOrCreateRoom(joinRoomParams, createRoomParams))
            {
                _callbacksService.AddCallbacks(this);
            }

            await UniTask.WaitUntil(() => _roomJoinStatus != null);

            return _roomJoinStatus!.Value;
        }

        public void OnCreatedRoom()
        {
            SetRoomJoinResult(true);
            _matchmaker.UpdateMasterClient();
        }

        public void OnCreateRoomFailed(short returnCode, string message)
        {
            SetRoomJoinResult(false, message);
        }

        public void OnDisconnected(DisconnectCause cause)
        {
            SetRoomJoinResult(false, cause.ToString());
        }
        public void OnJoinedRoom()
        {
            Debug.Log("OnJoinedRoom Start");
            SetRoomJoinResult(true);
            _matchmaker.UpdateMasterClient();
            InMatchmakingQueue.Value = true;

            var currentRoom = _matchmaker.Client.Value.CurrentRoom;

            Debug.Log($"PlayersData in room {currentRoom.PlayerCount}");

            if (currentRoom.PlayerCount != currentRoom.MaxPlayers)
            {
                return;
            }

            InMatchmakingQueue.Value = false;

            _matchmaker.IsRoomReady.Value = true;
        }

        public void OnJoinRandomFailed(short returnCode, string message)
        {
            SetRoomJoinResult(false, message);
        }

        public void OnJoinRoomFailed(short returnCode, string message)
        {
            SetRoomJoinResult(false, message);
        }

        public void OnLeftRoom()
        {
            Debug.Log("Left room");

            InMatchmakingQueue.Value = false;

            _matchmaker.IsRoomReady.Value = false;

            IsRoomClosed.Value = false;

            _callbacksService.RemoveCallbacks(this);

            waitForQueue.Value = false;
        }

        public void OnPlayerEnteredRoom(Player newPlayer)
        {
            Debug.Log(
                $"Player with name {newPlayer} entered room. PlayersData in room: {_matchmaker.Client.Value.CurrentRoom.PlayerCount}");

            var currentRoom = _matchmaker.Client.Value.CurrentRoom;

            if (currentRoom.PlayerCount != currentRoom.MaxPlayers)
            {
                return;
            }
            
            Debug.Log("Point 2");

            currentRoom.IsOpen = false;
            InMatchmakingQueue.Value = false;
            
            _matchmaker.IsRoomReady.Value = true;
            waitForQueue.Value = false;
        }

        public void OnPlayerLeftRoom(Player otherPlayer)
        {
            Debug.Log(
                $"Player with name {otherPlayer} left room. PlayersData in room: {_matchmaker.Client.Value.CurrentRoom.PlayerCount}");

            IsRoomClosed.Value = true;
            if (_matchmaker.IsMatchmaking.Value)
            {
                _matchmaker.PlayerLeftRoomInMatchmaking.Value = true;
            }
            _matchmaker.UpdateMasterClient();
        }

        private void SetRoomJoinResult(bool success, string message = null)
        {
            if (_roomJoinStatus is {HasValue: true})
            {
                return;
            }

            var result = new RoomJoinStatus
            {
                Error = message,
                RoomCode = _matchmaker.Client.Value.CurrentRoom?.Name,
                Success = success
            };

            _roomJoinStatus = new ReactiveProperty<RoomJoinStatus>(result);
        }

    }
}