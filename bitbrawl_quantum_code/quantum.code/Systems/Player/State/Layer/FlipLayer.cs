using Photon.Deterministic;
using Quantum.Core;

namespace Quantum.Systems.Player.State.Layer
{
    public unsafe class FlipLayer : BaseStateLayerHandler
    {
        protected override bool Filter(StateActionFlag flag)
        {
            return flag.HasFlag(StateActionFlag.Flip);
        }

        protected override void Execute(Frame f, EntityRef entity, PlayerStatus* layer, int value)
        {
            layer->Flip = FPMath.Clamp(layer->Flip + value, 0, int.MaxValue);
            f.AddOrRemove<FlipBlocked>(entity, layer->Flip > 0);
        }
    }
}