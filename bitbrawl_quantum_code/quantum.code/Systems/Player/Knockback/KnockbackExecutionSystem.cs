using Photon.Deterministic;

namespace Quantum.Systems.Player.Knockback
{
    public unsafe class KnockbackExecutionSystem : SystemSignalsOnly, ISignalOnKnockbackExecution
    {
        public void OnKnockbackExecution(Frame f, EntityRef hitEntity, FPVector2 knockbackDirection, FP knockbackPower)
        {
            // Executed but power too low so no need to add force
            if (knockbackPower <= FP._0)
                return;

            // Ultimate knockback when the hit entity is death
            QBoolean uKnockback = f.Has<DeathPercentage>(hitEntity) && f.Get<DeathPercentage>(hitEntity).Value >= FP._99;
            if (uKnockback)
                knockbackPower = FP.FromFloat_UNSAFE(250f);
            
            var knockbackData = f.FindAsset<KnockbackDataContainer>(f.RuntimeConfig.KnockbackDataContainer.Id);
            
            // Set the animation flag component based on knockbackPower
            f.Remove<InFlinchKnockback>(hitEntity);
            f.Remove<InFlyingKnockback>(hitEntity);
            
            if (knockbackPower <= knockbackData.FlyingKnockbackThreshold)
            {
                f.Add<InFlinchKnockback>(hitEntity);
            }
            else
            {
                f.Add<InFlyingKnockback>(hitEntity);
            }
            
            // U Knockback has a high KO power and no drag but in case we don't die this will kill us after x seconds
            if (uKnockback)
            {
                f.Add(hitEntity, new DeathMark { Timer = FP._3, Triggered = false });
            }
            
            // Add the velocity and the "InKnockback" component and blocks the input
            ProcessKnockback(f, knockbackData, hitEntity, knockbackDirection, knockbackPower, uKnockback);
        }
        
        private void ProcessKnockback(Frame f, KnockbackDataContainer knockbackData, EntityRef hitEntity, FPVector2 knockbackDirection, FP knockbackPower, QBoolean uKnockback)
        {
            if (!f.Unsafe.TryGetPointer<PhysicsBody2D>(hitEntity, out var physicsBody))
                return;
            
            // Start with a 'zero' state when hit by an attack, attacks can't "add up" with movement or previous knock back
            physicsBody->Velocity = FPVector2.Zero;
            
            // Calculate velocity
            FPVector2 velocity = knockbackDirection.Normalized * (knockbackPower * knockbackData.VelocityPerPower);
            
            // "Reflect" the initial velocity right this frame when needed
            if (velocity.Y < FP._0 && f.Has<IsGroundColliding>(hitEntity) ||
                velocity.Y > FP._0 && f.Has<IsTopColliding>(hitEntity))
            {
                velocity.Y *= -knockbackData.CollisionMultiplier;
            }
            if (velocity.X < FP._0 && f.Has<IsLeftColliding>(hitEntity) || 
                velocity.X > FP._0 && f.Has<IsRightColliding>(hitEntity))
            {
                velocity.X *= -knockbackData.CollisionMultiplier;
            }
            
            // Add InKnockback information (and flag) component
            f.AddOrGet<InKnockback>(hitEntity, out var inKnockback);
            inKnockback->Velocity = velocity;
            inKnockback->Duration = (knockbackData.StunnedFramesBase + knockbackPower * knockbackData.StunnedFramesPerPower) / f.UpdateRate;
            inKnockback->Gravity = FP._0;
            inKnockback->UKnockback = uKnockback;
            
            GameplayUtilities.SetInActionable(f, hitEntity, inKnockback->Duration);
            
            // Start moving the physics body based on the velocity
            physicsBody->AddLinearImpulse(velocity);
            
            // Blocks the input
            f.AddOrGet<KnockbackInputBlockDuration>(hitEntity, out var knockbackInputBlockDuration);
            knockbackInputBlockDuration->Duration = inKnockback->Duration;
        }
    }
}