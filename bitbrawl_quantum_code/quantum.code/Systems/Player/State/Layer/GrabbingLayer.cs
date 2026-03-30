using Photon.Deterministic;
using Quantum.Core;

namespace Quantum.Systems.Player.State.Layer
{
    public unsafe class GrabbingLayer : BaseStateLayerHandler
    {
        protected override bool Filter(StateActionFlag flag)
        {
            return flag.HasFlag(StateActionFlag.Grab);
        }

        protected override void Execute(Frame f, EntityRef entity, PlayerStatus* layer, int value)
        {
            layer->Grab = FPMath.Clamp(layer->Grab + value, 0, int.MaxValue);
            f.AddOrRemove<GrabbingBlocked>(entity, layer->Grab > 0);
        }
    }
}