using Photon.Deterministic;

namespace Quantum.Systems.Player.Knockback
{
    public unsafe class KnockbackExitSystem : SystemMainThread, ISignalOnKnockbackExit
    {
        public override void Update(Frame f)
        {            
            var filter = f.Filter<InKnockback, PhysicsBody2D>();
            while (filter.NextUnsafe(out var entity, out var inKnockback, out var physicsBody))
            {
                inKnockback->Duration -= f.DeltaTime;
                
                var knockbackData = f.FindAsset<KnockbackDataContainer>(f.RuntimeConfig.KnockbackDataContainer.Id);
                
                if (inKnockback->Duration <= FP._0 || 
                    inKnockback->Velocity.Magnitude <= knockbackData.ExitVelocityMagnitude) // Do not take gravity into account (on purpose)
                {
                    f.Signals.OnKnockbackExit(entity);
                }
            }
        }
        
        public void OnKnockbackExit(Frame f, EntityRef entityRef)
        {
            f.Remove<InKnockback>(entityRef);
            f.Remove<InFlinchKnockback>(entityRef);
            f.Remove<InFlyingKnockback>(entityRef);
            
            f.Remove<KnockbackInputBlockDuration>(entityRef);
            
            GameplayUtilities.SetRotation(f, entityRef, FP._0);

            if (f.Unsafe.TryGetPointer<PhysicsBody2D>(entityRef, out var physicsBody))
                physicsBody->GravityScale = FP._4;
        }
    }
}