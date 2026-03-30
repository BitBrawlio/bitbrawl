using Photon.Deterministic;
using Quantum.Core.Patterns;
using Quantum.Core.StateMachine;

namespace Quantum.Commands.State
{
    public class GameStateCommand : DeterministicCommand, ICommand
    {
        public MatchState State;

        public override void Serialize(BitStream stream)
        {
            var state = State.ToString();
            stream.Serialize(ref state);
        }

        public void Execute(Frame f)
        {
            GameStateMachine.SwitchState(f, State);
        }
    }
}