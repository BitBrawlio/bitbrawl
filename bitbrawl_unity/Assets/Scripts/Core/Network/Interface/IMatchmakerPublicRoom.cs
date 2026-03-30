using Cysharp.Threading.Tasks;
using UniRx;

namespace Core.Network.Interface
{
    public interface IMatchmakerPublicRoom
    {
        public IReactiveProperty<bool> InMatchmakingQueue { get; }
        public IReactiveProperty<int> MatchmakingQueueGameMode { get; }
        public IReactiveProperty<bool> IsRoomClosed { get; }

        public UniTask<RoomJoinStatus> JoinMatchmakingQueue(int gameMode = 0);

        public ReactiveProperty<bool> waitForQueue { get; }
    }
}