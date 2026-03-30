using System;
using Quantum;
using Quantum.Commands.State;
using Zenject;

namespace Gameplay.StateMachine
{
    public class GameStateMachine : IInitializable, IDisposable, IGameState
    {
        public event Action<MatchState> OnStateChange;

        public MatchState CurrentState
        {
            get => _currentState;
            private set
            {
                _currentState = value;
                OnStateChange?.Invoke(value);
            }
        }

        private MatchState _currentState = MatchState.Default;
        
        public void Initialize()
        {
            QuantumEvent.Subscribe<EventMatchStateChanged>(this, OnStateChanged);
        }
        
        public void Dispose()
        {
            QuantumEvent.UnsubscribeListener(this);
        }

        public void SwitchState(MatchState state)
        {
            GameStateCommand command = new GameStateCommand
            {
                State = state
            };
            
            QuantumRunner.Default.Game.SendCommand(command);
        }

        private void OnStateChanged(EventMatchStateChanged callback)
        {
            CurrentState = callback.NextState;
        }
    }
}