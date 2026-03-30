using System;
using Photon.Deterministic;
using Quantum;
using UniRx;

namespace Gameplay.Game.Mediator
{
    public interface IGameStateQuantumMediator
    {
        public IReadOnlyReactiveDictionary<PlayerRef, PlayerGameData> Players { get; }
        public IReadOnlyReactiveDictionary<int, PlayerGameData> Bots { get; }
        public IReadOnlyReactiveProperty<FP> PrepareRoundTime { get; }
        public IReadOnlyReactiveProperty<FP> RoundTime { get; }
        public IReadOnlyReactiveProperty<FP> EndGameTime { get; }
        public event Action<GameEndReasonType> OnGameEnd;
        public void SetObserver(IGameStateCallbackObserver callbackObserver);
    }
}