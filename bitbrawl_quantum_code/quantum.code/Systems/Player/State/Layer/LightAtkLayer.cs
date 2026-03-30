using Photon.Deterministic;
using Quantum.Core;

namespace Quantum.Systems.Player.State.Layer
{
    public unsafe class LightAtkLayer : BaseStateLayerHandler
    {
        protected override bool Filter(StateActionFlag flag)
        {
            return flag.HasFlag(StateActionFlag.LightAtk);
        }

        protected override void Execute(Frame f, EntityRef entity, PlayerStatus* layer, int value)
        {
            layer->LightAtk = FPMath.Clamp(layer->LightAtk + value, 0, int.MaxValue);
            f.AddOrRemove<LightAtkBlocked>(entity, layer->LightAtk > 0);
        }
    }
}