using Photon.Deterministic;

namespace Quantum.Systems.Player.Knockback
{
    public class KnockbackVerifyExecutionSystem : SystemSignalsOnly, ISignalOnKnockbackVerifyExecution
    {
        public void OnKnockbackVerifyExecution(Frame f, EntityRef targetEntity, FPVector2 knockbackDirection, FP knockbackPower)
        {
            if (!f.Has<KnockbackReceiveBlocked>(targetEntity) && !f.Has<Invulnerable>(targetEntity))
            {
                f.Signals.OnKnockbackExecution(targetEntity, knockbackDirection, knockbackPower);
            }
        }
    }
}