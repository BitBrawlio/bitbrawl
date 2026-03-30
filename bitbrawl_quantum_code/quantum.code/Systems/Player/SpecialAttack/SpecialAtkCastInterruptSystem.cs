using Photon.Deterministic;

namespace Quantum.Systems.Player.SpecAttack
{
    public unsafe class SpecialAtkCastInterruptSystem : SystemSignalsOnly, ISignalOnJumpExecuted,
        ISignalOnComponentAdded<Dashing>, ISignalOnTookDamage, ISignalOnComponentAdded<Stun>, ISignalOnKnockbackExecution
    {
        public void OnJumpExecuted(Frame f, EntityRef entity, JumpType jumpType)
        {
            Interrupt(f, entity);
        }

        public void OnAdded(Frame f, EntityRef entity, Dashing* component)
        {
            Interrupt(f, entity);
        }

        public void OnAdded(Frame f, EntityRef entity, Stun* component)
        {
            Interrupt(f, entity);
        }

        public void OnTookDamage(Frame f, int damage, EntityRef source, EntityRef entity)
        {
            Interrupt(f, entity);
        }

        public void OnKnockbackExecution(Frame f, EntityRef hitEntity, FPVector2 knockbackDirection, FP knockbackPower)
        {
            Interrupt(f, hitEntity);
        }

        private void Interrupt(Frame f, EntityRef entity)
        {
            if (!f.Has<SpecialAtkCast>(entity))
                return;

            f.Remove<SpecialAtkCast>(entity);

            var without = StateActionFlag.Jump;
            without |= StateActionFlag.Dash;
            without |= StateActionFlag.TakingDamage;
            without |= StateActionFlag.Knockback;

            f.Signals.OnSetAllModifiersExcept(entity, without, false);
        }
    }
}