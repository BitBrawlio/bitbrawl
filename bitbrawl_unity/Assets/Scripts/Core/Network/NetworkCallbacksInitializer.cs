using System.Collections.Generic;
using Core.Network.Interface;

namespace Core.Network
{
    public class NetworkCallbacksInitializer
    {
        public NetworkCallbacksInitializer(ISet<INetworkEventObservable> observables)
        {
            InitializeConnectionCallbacks();
            InitializeLobbyCallbacks();
            InitializeMatchmakingCallbacks();
            InitializeInRoomCallbacks();
            InitializeEventCallbacks();

            void InitializeConnectionCallbacks()
            {
                observables.Add(new NetworkEventObservable<IOnConnected>());
                observables.Add(new NetworkEventObservable<IOnConnectedToMaster>());
                observables.Add(new NetworkEventObservable<IOnDisconnected>());
                observables.Add(new NetworkEventObservable<IOnRegionListReceived>());
                observables.Add(new NetworkEventObservable<IOnCustomAuthenticationResponse>());
                observables.Add(new NetworkEventObservable<IOnCustomAuthenticationFailed>());
            }

            void InitializeLobbyCallbacks()
            {
                observables.Add(new NetworkEventObservable<IOnJoinedLobby>());
                observables.Add(new NetworkEventObservable<IOnLeftLobby>());
                observables.Add(new NetworkEventObservable<IOnRoomListUpdate>());
                observables.Add(new NetworkEventObservable<IOnLobbyStatisticsUpdate>());
            }

            void InitializeMatchmakingCallbacks()
            {
                observables.Add(new NetworkEventObservable<IOnFriendListUpdate>());
                observables.Add(new NetworkEventObservable<IOnCreatedRoom>());
                observables.Add(new NetworkEventObservable<IOnCreateRoomFailed>());
                observables.Add(new NetworkEventObservable<IOnJoinedRoom>());
                observables.Add(new NetworkEventObservable<IOnJoinRoomFailed>());
                observables.Add(new NetworkEventObservable<IOnJoinRandomFailed>());
                observables.Add(new NetworkEventObservable<IOnLeftRoom>());
            }

            void InitializeInRoomCallbacks()
            {
                observables.Add(new NetworkEventObservable<IOnPlayerEnteredRoom>());
                observables.Add(new NetworkEventObservable<IOnPlayerLeftRoom>());
                observables.Add(new NetworkEventObservable<IOnRoomPropertiesUpdate>());
                observables.Add(new NetworkEventObservable<IOnPlayerPropertiesUpdate>());
                observables.Add(new NetworkEventObservable<IOnMasterClientSwitched>());
            }

            void InitializeEventCallbacks()
            {
                observables.Add(new NetworkEventObservable<IOnEventCallback>());
                observables.Add(new NetworkEventObservable<IWebRpcCallback>());
                observables.Add(new NetworkEventObservable<IErrorInfoCallback>());
            }
        }
    }
}