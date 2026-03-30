using Photon.Deterministic;

namespace Gameplay.Game.Mediator
{
    public interface IGameStateCallbackObserver
    {
        public void OnGamePrepareTimerStarted();
        public void OnGamePrepareTimerExpired();
        public void OnGameRoundTimerInitialized(FP roundTime);
    }
}