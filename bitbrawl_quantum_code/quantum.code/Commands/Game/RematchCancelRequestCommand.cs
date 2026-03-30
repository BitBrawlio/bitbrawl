using Photon.Deterministic;
using Quantum.Core.Patterns;

namespace Quantum.Commands.Game
{
    public class RematchCancelRequestCommand : DeterministicCommand, ICommand
    {
        public PlayerRef Player;

        public override void Serialize(BitStream stream)
        {
            stream.Serialize(ref Player);
        }

        public void Execute(Frame f)
        {
            f.Signals.OnRematchCancelled(Player);
        }
    }
}