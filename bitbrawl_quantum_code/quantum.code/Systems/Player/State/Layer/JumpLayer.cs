using Photon.Deterministic;
using Quantum.Core;

namespace Quantum.Systems.Player.State.Layer
{
    public unsafe class JumpLayer : BaseStateLayerHandler
    {
        protected override bool Filter(StateActionFlag flag)
        {
            return flag.HasFlag(StateActionFlag.Jump);
        }

        protected override void Execute(Frame f, EntityRef entity, PlayerStatus* layer, int value)
        {
            layer->Jump = FPMath.Clamp(layer->Jump + value, 0, int.MaxValue);
            f.AddOrRemove<JumpBlocked>(entity, layer->Jump > 0);
        }
    }
}