using System;
using Core.Network.Interface;
using Cysharp.Threading.Tasks;
using Photon.Realtime;
using UniRx;
using UnityEngine;
using Utilities;

namespace Core.Network
{
    public class PrivateRoomMatchmaker : IMatchmakerPrivateRoom, IOnCreatedRoom, IOnCreateRoomFailed, IOnJoinedRoom,
        IOnJoinRoomFailed, IOnLeftRoom, IOnPlayerEnteredRoom, IOnPlayerLeftRoom,
        IDisposable, IOnDisconnected
    {
        private const int CODE_LENGHT = 6;
        private const byte MAX_PLAYERS = 2;
        private readonly INetworkCallbacksService _callbacksService;

        private readonly IMatchmaker _matchmaker;

        private ReactiveProperty<RoomJoinStatus> _roomJoinStatus;

        public PrivateRoomMatchmaker(IMatchmaker matchmaker, INetworkCallbacksService callbacksService)
        {
            _matchmaker = matchmaker;
            _matchmaker.PrivateRoomMatchmaker.Value = this;
            _callbacksService = callbacksService;
        }

        public void Dispose()
        {
            _callbacksService?.RemoveCallbacks(this);
        }

        public async UniTask<RoomJoinStatus> CreateRoom(int gameMode, bool isBotMatch = false)
        {
            _roomJoinStatus = null;

            var roomParams = new EnterRoomParams
            {
                RoomName = SimpleCodeGenerator.Generate(CODE_LENGHT)
            };

            var GameModeData = UnityDB.FindAsset<GameModeContainerAsset>("Resources/DB/Levels/GameModeAsset").Settings.GameMode;
            int maxPlayer = GameModeData[gameMode].teamCount * GameModeData[gameMode].teamMemberCount;

            var roomOptions = new RoomOptions
            {
                IsOpen = true,
                IsVisible = false,
                MaxPlayers = (byte)maxPlayer,
                Plugins = _matchmaker.MatchmakerPlugins,
                DeleteNullProperties = true
            };
            //if (isBotMatch) roomOptions.CustomRoomProperties = new ExitGames.Client.Photon.Hashtable { { "Bot", UnityEngine.Random.Range(0, 4) } };

            roomParams.RoomOptions = roomOptions;

            Debug.Log($"Creating room with code {roomParams.RoomName}");

            _matchmaker.IsBotMatch.Value = isBotMatch;
            _matchmaker.IsTournamentMatch.Value = false;
            if (isBotMatch)
            {
                BotNameData.instance.BeginBotMatch();
                await UniTask.WaitUntil(() => (_matchmaker.Client.Value.State == ClientState.ConnectedToMasterServer));
            }
            _matchmaker.GameMode.Value = gameMode;
            _matchmaker.IsMatchmaking.Value = isBotMatch;
            _matchmaker.PlayerLeftRoomInMatchmaking.Value = false;

            if (_matchmaker.Client.Value.OpCreateRoom(roomParams))
            {
                _callbacksService.AddCallbacks(this);
            }

            await UniTask.WaitUntil(() => _roomJoinStatus != null);

            return _roomJoinStatus!.Value;
        }

        public async UniTask<RoomJoinStatus> JoinRoom(string roomCode, int roomMode=0)
        {
            _roomJoinStatus = null;

            _matchmaker.GameMode.Value = roomMode;
            _matchmaker.IsMatchmaking.Value = false;
            _matchmaker.PlayerLeftRoomInMatchmaking.Value = false;

            var roomParams = new EnterRoomParams
            {
                RoomName = roomCode
            };

            var roomOptions = new RoomOptions
            {
                Plugins = _matchmaker.MatchmakerPlugins
            };

            roomParams.RoomOptions = roomOptions;

            Debug.Log($"Joining room with code {roomCode}");

            _matchmaker.IsTournamentMatch.Value = false;

            if (_matchmaker.Client.Value.OpJoinRoom(roomParams))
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
            Debug.Log($"PlayersData in room {_matchmaker.Client.Value.CurrentRoom.PlayerCount}");
            _matchmaker.UpdateMasterClient();
            SetRoomJoinResult(true);
        }

        public void OnJoinRoomFailed(short returnCode, string message)
        {
            SetRoomJoinResult(false, message);
        }

        public void OnLeftRoom()
        {
            var staticLoaderImageGameObject = GameObject.FindGameObjectsWithTag("StaticLoaderImage");
            foreach (GameObject staticLoader in staticLoaderImageGameObject)
            {
                staticLoader.GetComponent<UnityEngine.UI.Image>().enabled = true;
            }

            Debug.Log("Left room");

            SetRoomJoinResult(false);

            _roomJoinStatus = null;

            _callbacksService.RemoveCallbacks(this);
        }

        //TODO: Remove later. Test purpose only
        public void OnPlayerEnteredRoom(Player newPlayer)
        {
            Debug.Log(
                $"Player with name {newPlayer} entered room. PlayersData in room: {_matchmaker.Client.Value.CurrentRoom.PlayerCount}");
        }

        //TODO: Remove later. Test purpose only
        public void OnPlayerLeftRoom(Player otherPlayer)
        {
            Debug.Log(
                $"Player with name {otherPlayer} left room. PlayersData in room: {_matchmaker.Client.Value.CurrentRoom.PlayerCount}");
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
            
            switch (result.Error)
            {
                case ("Game full"):
                    {
                        result.Error = "Room is full";
                        break;
                    }
                case ("closed"):
                    {
                        result.Error = "Room is full";
                        break;
                    }
                case ("Game closed"):
                    {
                        result.Error = "Room is full";
                        break;
                    }
            }
            _matchmaker.IsRoomReady.Value = success;

            _roomJoinStatus = new ReactiveProperty<RoomJoinStatus>(result);
        }
    }
}