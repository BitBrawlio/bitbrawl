using System.Collections.Generic;
using Core.Network.Interface;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Photon.Realtime;
using Quantum;
using UniRx;
using UnityEngine;
using Zenject;

namespace Core.Network
{
    public struct RoomJoinStatus
    {
        public bool Success;

        [CanBeNull]
        public string Error;

        [CanBeNull]
        public string RoomCode;
    }

    public class Matchmaker : IMatchmaker, ITickable
    {
        private readonly BitbrawlLoadBalancingClient.BalancingClientFactory _balancingClientFactory;
        private Dictionary<PlayerRef, Player> _hashedPlayers;

        public string[] MatchmakerPlugins => new[] {"QuantumPlugin"};
        public ReactiveProperty<bool> IsRoomReady { get; }
        public ReactiveProperty<BitbrawlLoadBalancingClient> Client { get; }
        public ReactiveProperty<IMatchmakerPrivateRoom> PrivateRoomMatchmaker { get; }
        public ReactiveProperty<IMatchmakerPublicRoom> PublicRoomMatchmaker { get; }
        public ReactiveProperty<IMatchmakerTournamentRoom> TournamentRoomMatchmaker { get; }

        public ReactiveProperty<bool> IsBotMatch { get; }
        public ReactiveProperty<int> GameMode { get; }
        public ReactiveProperty<bool> IsMatchmaking { get; }
        public ReactiveProperty<bool> IsMasterClient { get; }
        public ReactiveProperty<bool> IsLeavingRoom { get; }
        public ReactiveProperty<bool> PlayerLeftRoomInMatchmaking { get; }
        public ReactiveProperty<bool> IsTournamentMatch { get; }

        public async UniTask<ConnectionStatus> Connect(string region, string nickname)
        {
            var appSettings = PhotonServerSettings.CloneAppSettings(PhotonServerSettings.Instance.AppSettings);


            _hashedPlayers = new Dictionary<PlayerRef, Player>();

            Client.Value?.Dispose();
            Client.Value =
                _balancingClientFactory.Create(appSettings.Protocol);


#if AI_BUILD
            string[] args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                Debug.Log(args[i]);
                if(args[i].Contains("-region"))
                {
                    region = args[i + 1];
                    break;
                }
            }
#endif
            return await Client.Value.ConnectUsingSettings(appSettings, nickname, region);
        }

        public void Disconnect(DisconnectCause disconnectCause)
        {
            IsRoomReady.Value = false;

            Client.Value.Disconnect(disconnectCause);
        }

        public async UniTask<bool> LeaveRoom()
        {
            IsRoomReady.Value = false;
            IsLeavingRoom.Value = true;

            if (!Client.Value.OpLeaveRoom(false))
            {
                return false;
            }

            await UniTask.WaitUntil(() => Client.Value.Connecting.Value == false);

            IsLeavingRoom.Value = false;
            return true;
        }

        public void SetHashedPlayer(PlayerRef playerRef)
        {
            if (!Client.HasValue)
            {
                return;
            }

            var currentRoom = Client.Value.CurrentRoom;

            if (currentRoom == null)
            {
                return;
            }

            var quantumRunner = QuantumRunner.Default;

            if (quantumRunner == null)
            {
                return;
            }

            var actorNr = quantumRunner.Game?.Frames.Verified.PlayerToActorId(playerRef);

            if (!actorNr.HasValue)
            {
                return;
            }

            var player = currentRoom.Players[actorNr.Value];

            _hashedPlayers[playerRef] = player;
        }

        public Player GetHashedPlayer(PlayerRef playerRef)
        {
            return !_hashedPlayers.ContainsKey(playerRef) ? null : _hashedPlayers[playerRef];
        }

        public void Tick()
        {
            Client.Value?.Service();
        }

        public void UpdateMasterClient()
        {
            if (Client.Value.CurrentRoom != null)
                IsMasterClient.Value = (Client.Value.CurrentRoom.Players[Client.Value.CurrentRoom.masterClientId] == Client.Value.LocalPlayer);
            else
                IsMasterClient.Value = false;
            //Debug.Log("Jyo master client" + IsMasterClient.Value + "masterClientId" + Client.Value.CurrentRoom.masterClientId + " " + Client.Value.LocalPlayer + " " + Client.Value.CurrentRoom.Players[Client.Value.CurrentRoom.masterClientId]);
        }
        public void CloseRoom()
        {
            Client.Value.CurrentRoom.IsOpen = false;
        }

        public void OpenRoom()
        {
            Client.Value.CurrentRoom.IsOpen = true;
        }

        public Matchmaker(BitbrawlLoadBalancingClient.BalancingClientFactory balancingClientFactory)
        {
            _balancingClientFactory = balancingClientFactory;

            Client = new ReactiveProperty<BitbrawlLoadBalancingClient>();
            IsRoomReady = new ReactiveProperty<bool>();
            PrivateRoomMatchmaker = new ReactiveProperty<IMatchmakerPrivateRoom>();
            PublicRoomMatchmaker = new ReactiveProperty<IMatchmakerPublicRoom>();
            TournamentRoomMatchmaker = new ReactiveProperty<IMatchmakerTournamentRoom>();
            IsBotMatch = new ReactiveProperty<bool>();
            GameMode = new ReactiveProperty<int>();
            IsMatchmaking = new ReactiveProperty<bool>();
            IsMasterClient = new ReactiveProperty<bool>();
            IsLeavingRoom = new ReactiveProperty<bool>();
            PlayerLeftRoomInMatchmaking = new ReactiveProperty<bool>();
            IsTournamentMatch = new ReactiveProperty<bool>();
        }
    }
}