using Photon.Deterministic;
using Quantum;

namespace Gameplay.Room.Mediator
{
    public interface IRoomCallbacksObserver
    {
        public void OnPlayerJoined(PlayerRef player, int selectedIndex, bool isBot);
        public void OnPlayerLeft(PlayerRef player, bool isBot);
        public void OnPlayerUpdate(PlayerRef player, int selectedIndex, bool isReady, bool isBot);
        public void OnAllPlayersReady();
        public void OnTimerStarted(FP value);
        public void OnTimerUpdate(FP value);
        public void OnTimerExpired();
        public void OnSpectatorUpdate(int count);
        public void OnCharacterSelectExpired();
    }
}