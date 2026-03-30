using Photon.Deterministic;

namespace Quantum.Systems.Player.State.Layer
{
    public unsafe class SpecialAtkLayer : BaseStateLayerHandler
    {
        protected override bool Filter(StateActionFlag flag)
        {
            return flag.HasFlag(StateActionFlag.SpecialAtk);
        }

        protected override void Execute(Frame f, EntityRef entity, PlayerStatus* layer, int value)
        {
            layer->SpecialAtk = FPMath.Clamp(layer->SpecialAtk + value, 0, int.MaxValue);
            f.AddOrRemove<SpecialAtkBlocked>(entity, layer->SpecialAtk > 0);
        }
    }
}