using Photon.Deterministic;
using Quantum.Core.Patterns;

namespace Quantum.Commands.Game
{
    public class PlayerInputBlockCommand : DeterministicCommand, ICommand
    {
        public PlayerRef PlayerRef;
        public bool BlockInput;

        public override void Serialize(BitStream stream)
        {
            stream.Serialize(ref BlockInput);
            stream.Serialize(ref PlayerRef);
        }

        public void Execute(Frame f)
        {
            var filter = f.Filter<PlayerLink>();

            while (filter.Next(out var entity, out var playerLink))
            {
                if (!playerLink.Player.Equals(PlayerRef))
                    continue;

                var exceptFlag = StateActionFlag.TakingDamage;
                exceptFlag |= StateActionFlag.Knockback;
                exceptFlag |= StateActionFlag.Gravity;
                exceptFlag |= StateActionFlag.Grab;

                f.Signals.OnSetAllModifiersExcept(entity, exceptFlag, BlockInput);
            }
        }
    }
}