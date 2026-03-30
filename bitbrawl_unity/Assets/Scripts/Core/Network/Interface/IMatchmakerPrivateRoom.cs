using Cysharp.Threading.Tasks;

namespace Core.Network.Interface
{
    public interface IMatchmakerPrivateRoom
    {
        public UniTask<RoomJoinStatus> CreateRoom(int gameMode, bool isBotMatch = false);
        public UniTask<RoomJoinStatus> JoinRoom(string roomCode, int roomMode=0);
    }
}