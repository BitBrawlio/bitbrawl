using Photon.Deterministic;

namespace Quantum.Systems.Player.Attack
{
    public unsafe class AttackInterruptSystem : SystemSignalsOnly, 
        ISignalOnComponentAdded<Dashing>, 
        ISignalOnComponentAdded<Stun>,
        ISignalOnJumpExecuted,
        ISignalOnTookDamage, 
        ISignalOnKnockbackExecution
    {
        
        public void OnAdded(Frame f, EntityRef entity, Dashing* component)
        {
            Interrupt(f, entity);
        }        
        
        public void OnAdded(Frame f, EntityRef target, Stun* component)
        {
            Interrupt(f, target);
        }
        
        public void OnJumpExecuted(Frame f, EntityRef entity, JumpType jumpType)
        {
            Interrupt(f, entity);
        }
        
        public void OnTookDamage(Frame f, int damage, EntityRef source, EntityRef target)
        {
            Interrupt(f, target);
        }

        public void OnKnockbackExecution(Frame f, EntityRef hitEntity, FPVector2 knockbackDirection, FP knockbackPower)
        {
            Interrupt(f, hitEntity);
        }
        
        private void Interrupt(Frame f, EntityRef entity)
        {
            if (f.Has<RegularAttack>(entity))
                f.Remove<RegularAttack>(entity);           
            
            if (f.Has<NextRegularAttack>(entity))
                f.Remove<NextRegularAttack>(entity);
            
            if (f.Has<ComboTimer>(entity))
                f.Remove<ComboTimer>(entity);
            
            if (f.Has<ComboCounter>(entity))
                f.Remove<ComboCounter>(entity);
        }
    }
}