using System;
using Core.Network.Interface;
using Cysharp.Threading.Tasks;
using ExitGames.Client.Photon;
using Photon.Realtime;
using UniRx;
using UnityEngine;
using Zenject;

namespace Core.Network
{
    public struct ConnectionStatus
    {
        public string DisconnectCause;
        public bool Connected;
    }

    public class BitbrawlLoadBalancingClient : LoadBalancingClient, IOnConnectedToMaster, IOnDisconnected, IDisposable
    {
        private const string BEST_REGION_SUMMARY_KEY = "Quantum_BestRegionSummary";

        public readonly IReadOnlyReactiveProperty<bool> Connecting;
        public readonly ReactiveProperty<ConnectionStatus> ConnectionStatus;

        private readonly INetworkCallbacksService _callbacksService;
        private readonly CompositeDisposable _compositeDisposable;

        private ReactiveProperty<bool> _connecting;

        public BitbrawlLoadBalancingClient(ConnectionProtocol protocol, INetworkCallbacksService callbacksService) :
            base(protocol)
        {
            _callbacksService = callbacksService;
            _callbacksService.AddCallbacks(this);

            LoadBalancingPeer.SentCountAllowance = 9;

            _compositeDisposable = new CompositeDisposable();

            _connecting = new ReactiveProperty<bool>().AddTo(_compositeDisposable);

            Connecting = _connecting;

            ConnectionStatus =
                new ReactiveProperty<ConnectionStatus>().AddTo(_compositeDisposable);

            StateChanged += OnStateChanged;

        }

        private void OnStateChanged(ClientState prevState, ClientState currState)
        {
            _connecting.Value = true;

            switch (currState)
            {
                case ClientState.Disconnected:
                    _connecting.Value = false;
                    break;
                case ClientState.ConnectedToMasterServer:
                    _connecting.Value = false;
                    break;
                case ClientState.Joined:
                    _connecting.Value = false;
                    break;
            }
        }

        public void Dispose()
        {
            Debug.Log("Dispose client");

            _compositeDisposable.Dispose();
            _compositeDisposable.Clear();
            ConnectionStatus.Dispose();
            _callbacksService.RemoveCallbacks(this);

            StateChanged -= OnStateChanged;
        }

        public virtual async UniTask<ConnectionStatus> ConnectUsingSettings(AppSettings appSettings, string nickname,
            string region)
        {
            if (string.IsNullOrEmpty(nickname.Trim()))
            {
                SetConnectedStatus(false, "Nickname not set");

                return ConnectionStatus.Value;
            }

            LocalPlayer.NickName = nickname;

            if (string.IsNullOrEmpty(appSettings.FixedRegion))
            {
                // Hand in the last ping summary to chose best region more quickly.
                appSettings.BestRegionSummaryFromStorage = PlayerPrefs.GetString(BEST_REGION_SUMMARY_KEY);
            }

            // Overwrite region
            if (!string.IsNullOrEmpty(appSettings.Server))
            {
                // Direct connect will not set a region
                appSettings.FixedRegion = string.Empty;
            }
            else
            {
                // Connections to nameserver require an app id
                if (string.IsNullOrEmpty(appSettings.AppIdRealtime.Trim()))
                {
                    SetConnectedStatus(false,
                        "AppId not set.\n\nSearch or create PhotonServerSettings and configure an AppId.");

                    return ConnectionStatus.Value;
                }

                appSettings.FixedRegion = region;

            }

            if (!ConnectUsingSettings(appSettings))
            {
                SetConnectedStatus(false, "Cant connect using settings");
            }


            await UniTask.WaitUntil(() => Connecting.Value == false);

            return ConnectionStatus.Value;
        }

        public void OnConnectedToMaster()
        {

            // Save the latest ping summary to the disk.
            if (!string.IsNullOrEmpty(SummaryToCache))
            {
                PlayerPrefs.SetString(BEST_REGION_SUMMARY_KEY, SummaryToCache);
                SummaryToCache = null;
            }

            SetConnectedStatus(true);
        }

        public void OnDisconnected(DisconnectCause cause)
        {
            _callbacksService?.RemoveCallbacks(this);

            SetConnectedStatus(false, cause.ToString());
        }

        private void SetConnectedStatus(bool connected, string disconnectCause = null)
        {
            ConnectionStatus.Value = new ConnectionStatus
            {
                Connected = connected,
                DisconnectCause = disconnectCause
            };
        }

        public class BalancingClientFactory : PlaceholderFactory<ConnectionProtocol, BitbrawlLoadBalancingClient>
        {
        }
    }
}