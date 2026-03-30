using System;
using Quantum;

namespace Gameplay.StateMachine
{
    public interface IGameState
    {
        public event Action<MatchState> OnStateChange; 
        public MatchState CurrentState { get; }
        public void SwitchState(MatchState state);
    }
}