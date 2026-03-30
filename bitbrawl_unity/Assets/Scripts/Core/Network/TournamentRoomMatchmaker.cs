using System;
using Core.Network.Interface;
using Cysharp.Threading.Tasks;
using Photon.Realtime;
using UniRx;
using UnityEngine;

namespace Core.Network
{
    public class TournamentRoomMatchmaker : IMatchmakerTournamentRoom, IOnCreatedRoom, IOnCreateRoomFailed, IOnJoinedRoom,
        IOnJoinRoomFailed, IOnLeftRoom, IOnPlayerEnteredRoom, IOnPlayerLeftRoom,
        IDisposable, IOnDisconnected
    {
        private readonly INetworkCallbacksService _callbacksService;

        private readonly IMatchmaker _matchmaker;

        private ReactiveProperty<RoomJoinStatus> _roomJoinStatus;

        public TournamentRoomMatchmaker(IMatchmaker matchmaker, INetworkCallbacksService callbacksService)
        {
            _matchmaker = matchmaker;
            _matchmaker.TournamentRoomMatchmaker.Value = this;
            _callbacksService = callbacksService;
        }

        public void Dispose()
        {
            _callbacksService?.RemoveCallbacks(this);
        }

        public async UniTask<RoomJoinStatus> CreateOrJoinRoom(string roomCode, byte maxPlayers)
        {
            _roomJoinStatus = null;

            var roomParams = new EnterRoomParams
            {
                RoomName = roomCode
            };

            // Set player propery with UserId so we can identify users in room
            _matchmaker.Client.Value.LocalPlayer.CustomProperties.Add("BBUID", BackboneManager.Client.User.UserId); //SetPlayerProperty("BBUID", BackboneManager.Client.User.UserId);
            _matchmaker.IsTournamentMatch.Value = true;

            var roomOptions = new RoomOptions
            {
                IsOpen = true,
                IsVisible = false,
                // Set max players for room based on tournament phase setting
                MaxPlayers = 0,
                Plugins = _matchmaker.MatchmakerPlugins,
                DeleteNullProperties = true
            };

            roomParams.RoomOptions = roomOptions;

            Debug.Log($"Creating or Joining room with code {roomCode}");

            if (_matchmaker.Client.Value.OpJoinOrCreateRoom(roomParams))
            {
                _callbacksService.AddCallbacks(this);
            }

            await UniTask.WaitUntil(() => _roomJoinStatus != null);

            return _roomJoinStatus!.Value;
        }

        public async UniTask<RoomJoinStatus> SpectatorJoinRoom(string roomCode)
        {
            _roomJoinStatus = null;

            var roomParams = new EnterRoomParams
            {
                RoomName = roomCode
            };

            // Set player propery with UserId so we can identify users in room
            //_matchmaker.Client.Value.LocalPlayer.CustomProperties.Add("BBUID", BackboneManager.Client.User.UserId); //SetPlayerProperty("BBUID", BackboneManager.Client.User.UserId);

            var roomOptions = new RoomOptions
            {
                IsOpen = true,
                IsVisible = false,
                // Set max players for room based on tournament phase setting
                MaxPlayers = 0,
                Plugins = _matchmaker.MatchmakerPlugins,
                DeleteNullProperties = true
            };

            roomParams.RoomOptions = roomOptions;

            Debug.Log($"Creating or Joining room with code {roomCode}");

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
        }

        public void OnCreateRoomFailed(short returnCode, string message)
        {
            SetRoomJoinResult(false, message);
            Debug.Log("tournament OnCreateRoomFailed" + returnCode + "message" + message);
        }

        public void OnDisconnected(DisconnectCause cause)
        {
            SetRoomJoinResult(false, cause.ToString());
        }

        public void OnJoinedRoom()
        {
            Debug.Log($"PlayersData in room {_matchmaker.Client.Value.CurrentRoom.PlayerCount}");

            TournamentMatchHandler.instance.GetTournamentHubScreen().gameObject.SetActive(false);
            TournamentSingleton.instance.SetActive(false);

            SetRoomJoinResult(true);
        }

        public void OnJoinRoomFailed(short returnCode, string message)
        {
            SetRoomJoinResult(false, message);
            TournamentMatchHandler.instance.MatchClosedPopup();
        }

        public void OnLeftRoom()
        {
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
        }

        private void SetRoomJoinResult(bool success, string message = null)
        {
            if (_roomJoinStatus is { HasValue: true })
            {
                return;
            }

            var result = new RoomJoinStatus
            {
                Error = message,
                RoomCode = _matchmaker.Client.Value.CurrentRoom?.Name,
                Success = success
            };

            _matchmaker.IsRoomReady.Value = success;

            _roomJoinStatus = new ReactiveProperty<RoomJoinStatus>(result);
        }
    }
}