using Photon.Deterministic;
using Quantum.Core;

namespace Quantum.Systems.Player.State.Layer
{
    public unsafe class MovementLayer : BaseStateLayerHandler
    {
        protected override bool Filter(StateActionFlag flag)
        {
            return flag.HasFlag(StateActionFlag.Movement);
        }

        protected override void Execute(Frame f, EntityRef entity, PlayerStatus* status, int value)
        {
            status->Move = FPMath.Clamp(status->Move + value, 0, int.MaxValue);
            f.AddOrRemove<MoveBlocked>(entity, status->Move > 0);
        }
    }
}