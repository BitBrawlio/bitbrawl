using Cysharp.Threading.Tasks;

namespace Core.Network.Interface
{
    public interface IMatchmakerTournamentRoom
    {
        public UniTask<RoomJoinStatus> CreateOrJoinRoom(string roomCode, byte maxPlayers);
        public UniTask<RoomJoinStatus> SpectatorJoinRoom(string roomCode);
    }
}