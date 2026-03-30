using System;
using System.Collections.Generic;
using System.Linq;
using Core.Network.Interface;
using ExitGames.Client.Photon;
using Photon.Realtime;
using UniRx;
using Zenject;

namespace Core.Network
{
    public class NetworkCallbacksService : IInitializable, IDisposable,
        INetworkCallbacksService, IConnectionCallbacks, ILobbyCallbacks, IMatchmakingCallbacks, IInRoomCallbacks,
        IOnEventCallback,
        IWebRpcCallback, IErrorInfoCallback
    {
        private readonly HashSet<INetworkEventObservable> _observables;

        private readonly IMatchmaker _matchmaker;
        private readonly CompositeDisposable _disposables;

        public NetworkCallbacksService(IMatchmaker matchmaker)
        {
            _matchmaker = matchmaker;
            _observables = new HashSet<INetworkEventObservable>();
            _disposables = new CompositeDisposable();
        }

        public void Initialize()
        {
            var networkCallbacksInitializer = new NetworkCallbacksInitializer(_observables);

            _matchmaker.Client.ObserveEveryValueChanged(x => x.Value).Subscribe(client =>
            {
                client?.AddCallbackTarget(this);
            }).AddTo(_disposables);
        }

        public void Dispose()
        {
            if (_matchmaker.Client.HasValue)
                _matchmaker.Client.Value?.RemoveCallbackTarget(this);

            _disposables.Dispose();
            _observables.Clear();
        }

        public void AddCallbacks(object obj)
        {
            foreach (var observable in _observables)
                observable.AddObserver(obj);
        }

        public void RemoveCallbacks(object obj)
        {
            foreach (var observable in _observables)
                observable.RemoveObserver(obj);
        }

        private IList<T> Get<T>()
        {
            var observable = _observables.First(x => x is NetworkEventObservable<T>) as NetworkEventObservable<T>;
            return observable?.GetObservers();
        }

        #region IConnectionCallbacks

        public void OnConnected()
        {
            var observers = Get<IOnConnected>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnConnected();
        }

        public void OnConnectedToMaster()
        {
            var observers = Get<IOnConnectedToMaster>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnConnectedToMaster();
        }

        public void OnDisconnected(DisconnectCause cause)
        {
            var observers = Get<IOnDisconnected>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnDisconnected(cause);
        }

        public void OnRegionListReceived(RegionHandler regionHandler)
        {
            var observers = Get<IOnRegionListReceived>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnRegionListReceived(regionHandler);
        }

        public void OnCustomAuthenticationResponse(Dictionary<string, object> data)
        {
            var observers = Get<IOnCustomAuthenticationResponse>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnCustomAuthenticationResponse(data);
        }

        public void OnCustomAuthenticationFailed(string debugMessage)
        {
            var observers = Get<IOnCustomAuthenticationFailed>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnCustomAuthenticationFailed(debugMessage);
        }

        #endregion

        #region ILobbyCallbacks

        public void OnJoinedLobby()
        {
            var observers = Get<IOnJoinedLobby>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnJoinedLobby();
        }

        public void OnLeftLobby()
        {
            var observers = Get<IOnLeftLobby>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnLeftLobby();
        }

        public void OnRoomListUpdate(List<RoomInfo> roomList)
        {
            var observers = Get<IOnRoomListUpdate>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnRoomListUpdate(roomList);
        }

        public void OnLobbyStatisticsUpdate(List<TypedLobbyInfo> lobbyStatistics)
        {
            var observers = Get<IOnLobbyStatisticsUpdate>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnLobbyStatisticsUpdate(lobbyStatistics);
        }

        #endregion

        #region IMatchmakingCallbacks

        public void OnFriendListUpdate(List<FriendInfo> friendList)
        {
            var observers = Get<IOnFriendListUpdate>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnFriendListUpdate(friendList);
        }

        public void OnCreatedRoom()
        {
            var observers = Get<IOnCreatedRoom>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnCreatedRoom();
        }

        public void OnCreateRoomFailed(short returnCode, string message)
        {
            var observers = Get<IOnCreateRoomFailed>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnCreateRoomFailed(returnCode, message);
        }

        public void OnJoinedRoom()
        {
            var observers = Get<IOnJoinedRoom>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnJoinedRoom();
        }

        public void OnJoinRoomFailed(short returnCode, string message)
        {
            var observers = Get<IOnJoinRoomFailed>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnJoinRoomFailed(returnCode, message);
        }

        public void OnJoinRandomFailed(short returnCode, string message)
        {
            var observers = Get<IOnJoinRandomFailed>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnJoinRandomFailed(returnCode, message);
        }

        public void OnLeftRoom()
        {
            var observers = Get<IOnLeftRoom>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnLeftRoom();
        }

        #endregion

        #region IInRoomCallbacks

        public void OnPlayerEnteredRoom(Player newPlayer)
        {
            var observers = Get<IOnPlayerEnteredRoom>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnPlayerEnteredRoom(newPlayer);
        }

        public void OnPlayerLeftRoom(Player otherPlayer)
        {
            var observers = Get<IOnPlayerLeftRoom>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnPlayerLeftRoom(otherPlayer);
        }

        public void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
        {
            var observers = Get<IOnRoomPropertiesUpdate>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnRoomPropertiesUpdate(propertiesThatChanged);
        }

        public void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
        {
            var observers = Get<IOnPlayerPropertiesUpdate>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnPlayerPropertiesUpdate(targetPlayer, changedProps);
        }

        public void OnMasterClientSwitched(Player newMasterClient)
        {
            var observers = Get<IOnMasterClientSwitched>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnMasterClientSwitched(newMasterClient);
        }

        #endregion

        #region IEventCallbacks

        public void OnEvent(EventData photonEvent)
        {
            var observers = Get<Photon.Realtime.IOnEventCallback>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnEvent(photonEvent);
        }

        public void OnWebRpcResponse(OperationResponse response)
        {
            var observers = Get<Photon.Realtime.IWebRpcCallback>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnWebRpcResponse(response);
        }

        public void OnErrorInfo(ErrorInfo errorInfo)
        {
            var observers = Get<Photon.Realtime.IErrorInfoCallback>();

            for (var i = observers.Count - 1; i >= 0; i--)
                observers[i]?.OnErrorInfo(errorInfo);
        }

        #endregion
    }
}