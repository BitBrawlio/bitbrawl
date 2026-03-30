using Photon.Deterministic;

namespace Quantum.Systems.Player
{
    public unsafe class HitStopSystem : SystemMainThread, 
        ISignalOnHitStop
    {
        // PUBLIC MEMBERS 
        
        public override void Update(Frame f)
        {
            var filter = f.Filter<HitStop>();
            while (filter.NextUnsafe(out var entity, out var hitStop))
            {
                hitStop->time += f.Global->DeltaTime;
                if (hitStop->time >= hitStop->duration)
                {
                    HitStopEnd(f, hitStop);
                }
            }
        }
        
        public void OnHitStop(Frame f, EntityRef casterEntity, EntityRef targetEntity, FP damage)
        {
            f.AddOrGet<HitStop>(casterEntity, out var casterHitStop);
            f.AddOrGet<HitStop>(targetEntity, out var targetHitStop);
            HitStopStart(f, casterEntity, casterHitStop, true, damage);
            HitStopStart(f, targetEntity, targetHitStop, false, damage);
        }
        
        // PRIVATE MEMBERS
                
        private static void HitStopStart(Frame f, EntityRef entity, HitStop* hitStop, bool caster, FP damage)
        {
            // Freeze animator when found
            if (f.Unsafe.TryGetPointer<CustomAnimator>(entity, out var animator))
                animator->freeze = true;
            
            // Get velocity and disable body for the time being
            FPVector2 velocity = FPVector2.Zero;
            if (f.Has<PhysicsBody2D>(entity))
            {
                velocity = f.Get<PhysicsBody2D>(entity).Velocity;
                GameplayUtilities.DisablePhysicsBody(f, entity);
            }
            
            // Hit stun duration based on several variable
            FP duration = f.RuntimeConfig.HitStopTime;
            
            FP maxDamage = FP.FromFloat_UNSAFE(10f);
            FP minDamage = FP.FromFloat_UNSAFE(7.5f);
            FP damageMultiplier = FPMath.Clamp(damage, minDamage, maxDamage) / maxDamage;
            duration *= damageMultiplier;
            
            if (caster)
            {
                duration /= FP.FromFloat_UNSAFE(1.35f);
            }
            
            // Set the component with the correct values
            hitStop->entityRef = entity;
            hitStop->time = FP._0;
            hitStop->previousVelocity = velocity;
            hitStop->duration = duration;
        }
        
        private static void HitStopEnd(Frame f, HitStop* hitStop)
        {
            EntityRef entity = hitStop->entityRef;
            
            f.Remove<HitStop>(entity);
            
            if (f.Unsafe.TryGetPointer<CustomAnimator>(entity, out var animator))
            {
                animator->freeze = false;
            }
            
            GameplayUtilities.EnablePhysicsBody(f, entity, hitStop->previousVelocity);
        }
    }
}
