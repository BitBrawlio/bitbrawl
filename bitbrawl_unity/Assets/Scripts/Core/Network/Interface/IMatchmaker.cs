using Cysharp.Threading.Tasks;
using Photon.Realtime;
using Quantum;
using UniRx;

namespace Core.Network.Interface
{
    public interface IMatchmaker
    {
        public string[] MatchmakerPlugins { get; }
        public ReactiveProperty<bool> IsRoomReady { get; }
        public ReactiveProperty<BitbrawlLoadBalancingClient> Client { get; }
        public ReactiveProperty<IMatchmakerPrivateRoom> PrivateRoomMatchmaker { get; }
        public ReactiveProperty<IMatchmakerPublicRoom> PublicRoomMatchmaker { get; }
        public ReactiveProperty<IMatchmakerTournamentRoom> TournamentRoomMatchmaker { get; }
        public UniTask<ConnectionStatus> Connect(string region, string nickname);
        public void Disconnect(DisconnectCause disconnectCause = DisconnectCause.DisconnectByClientLogic);
        public UniTask<bool> LeaveRoom();

        public void SetHashedPlayer(PlayerRef playerRef);
        public Player GetHashedPlayer(PlayerRef playerRef);
        public ReactiveProperty<bool> IsBotMatch { get; }
        public ReactiveProperty<int> GameMode { get; }
        public ReactiveProperty<bool> IsMatchmaking { get; }
        public ReactiveProperty<bool> IsMasterClient { get; }
        public ReactiveProperty<bool> IsLeavingRoom { get; }
        public ReactiveProperty<bool> PlayerLeftRoomInMatchmaking { get; }
        public void UpdateMasterClient();
        public void CloseRoom();
        public void OpenRoom();
        public ReactiveProperty<bool> IsTournamentMatch { get; }
    }
}