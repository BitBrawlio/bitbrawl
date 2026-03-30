using Photon.Deterministic;

namespace Quantum.Systems.Player.State.Layer
{
    public unsafe class KnockbackLayer : BaseStateLayerHandler
    {
        protected override bool Filter(StateActionFlag flag)
        {
            return flag.HasFlag(StateActionFlag.Knockback);
        }

        protected override void Execute(Frame f, EntityRef entity, PlayerStatus* status, int value)
        {
            status->Knockback = FPMath.Clamp(status->Knockback + value, 0, int.MaxValue);
            f.AddOrRemove<KnockbackReceiveBlocked>(entity, status->Knockback > 0);
        }
    }
}