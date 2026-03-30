using Photon.Deterministic;
using Quantum;
using UniRx;

namespace Gameplay.Game.Mediator
{
    public class PlayerGameData
    {
        public IReactiveProperty<PlayerRef> PlayerRef { get; } = new ReactiveProperty<PlayerRef>();
        public IReactiveProperty<bool> IsBot { get; } = new ReactiveProperty<bool>();
        public IReactiveProperty<CharacterType> SelectedCharacterType { get; } = new ReactiveProperty<CharacterType>();
        public IReactiveProperty<int> MaxHealth { get; } = new ReactiveProperty<int>();
        public IReactiveProperty<int> CurHealth { get; } = new ReactiveProperty<int>();

        public IReactiveProperty<int> MaxLives { get; } = new ReactiveProperty<int>();
        public IReactiveProperty<int> CurLives { get; } = new ReactiveProperty<int>();

        public IReactiveProperty<int> playerTeam { get; } = new ReactiveProperty<int>();

        public IReactiveProperty<FP> MaxSpecialAtkCooldown { get; } = new ReactiveProperty<FP>();
        public IReactiveProperty<FP> CurSpecialAtkCooldown { get; } = new ReactiveProperty<FP>();
        public IReactiveProperty<FP> MaxDashCooldown { get; } = new ReactiveProperty<FP>();
        public IReactiveProperty<FP> CurDashCooldown { get; } = new ReactiveProperty<FP>();
        public IReactiveProperty<FPVector2> CurPosition { get; } = new ReactiveProperty<FPVector2>();
    }
}