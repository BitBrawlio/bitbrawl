using Photon.Deterministic;

namespace Quantum.Systems.Player.State.Layer
{
    public unsafe class TakingDamageLayer : BaseStateLayerHandler
    {
        protected override bool Filter(StateActionFlag flag)
        {
            return flag.HasFlag(StateActionFlag.TakingDamage);
        }

        protected override void Execute(Frame f, EntityRef entity, PlayerStatus* layer, int value)
        {
            layer->TakingDamage = FPMath.Clamp(layer->TakingDamage + value, 0, int.MaxValue);
            f.AddOrRemove<TakingDamageBlocked>(entity, layer->TakingDamage > 0);
        }
    }
}