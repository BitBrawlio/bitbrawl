using Photon.Deterministic;
using Quantum.Core;

namespace Quantum.Systems.Player.State.Layer
{
    public unsafe class DashLayer : BaseStateLayerHandler
    {
        protected override bool Filter(StateActionFlag flag)
        {
            return flag.HasFlag(StateActionFlag.Dash);
        }

        protected override void Execute(Frame f, EntityRef entity, PlayerStatus* layer, int value)
        {
            layer->Dash = FPMath.Clamp(layer->Dash + value, 0, int.MaxValue);
            f.AddOrRemove<DashBlocked>(entity, layer->Dash > 0);
        }
    }
}