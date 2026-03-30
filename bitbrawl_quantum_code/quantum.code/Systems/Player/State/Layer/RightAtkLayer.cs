using Photon.Deterministic;
using Quantum.Core;

namespace Quantum.Systems.Player.State.Layer
{
    public unsafe class RightAtkLayer : BaseStateLayerHandler
    {
        protected override bool Filter(StateActionFlag flag)
        {
            return flag.HasFlag(StateActionFlag.RightAtk);
        }

        protected override void Execute(Frame f, EntityRef entity, PlayerStatus* layer, int value)
        {
            layer->RightAtk = FPMath.Clamp(layer->RightAtk + value, 0, int.MaxValue);
            f.AddOrRemove<RightAtkBlocked>(entity, layer->RightAtk > 0);
        }
    }
}