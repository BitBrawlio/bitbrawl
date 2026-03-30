using Quantum;
using UniRx;

namespace Gameplay.Room.Mediator
{
    public interface IRoomUIQuantumMediator
    {
        public IReadOnlyReactiveDictionary<PlayerRef, int> ActivePlayers { get; }
        public void SetObserver(IRoomCallbacksObserver callbacksObserver);
        public void UpdateSelectedIndex(PlayerRef player, int characterIndex, int teamIndex, bool isReady);
        public void ManageBot(int teamIndex, int characterIndex, int playerIndex, bool isAdd);
    }
}