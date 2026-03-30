using Quantum;
using UniRx;

namespace Gameplay.EndGame.Mediator
{
    public interface IEndGameQuantumMediator
    {
        public IReadOnlyReactiveCollection<PlayerEndGameData> PlayersData { get; }
        public ReactiveCommand<RematchRequestData> RematchRequestCommand { get; }
        public ReactiveCommand<GameEndReasonType> GameEndCommand { get; }
        public AsyncReactiveCommand RematchReadyCommand { get; }
        public void Rematch(PlayerRef player);
        public void RematchCanceled(PlayerRef player);
    }
}