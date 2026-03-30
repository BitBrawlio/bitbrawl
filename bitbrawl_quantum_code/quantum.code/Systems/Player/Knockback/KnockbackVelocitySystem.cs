using Photon.Deterministic;

namespace Quantum.Systems.Player.Knockback
{
    public class KnockbackVelocitySystem : SystemMainThread
    {
        public override unsafe void Update(Frame f)
        {            
            var filter = f.Filter<InKnockback>();
            while (filter.NextUnsafe(out var entity, out var inKnockback))
            {
                if (f.Unsafe.TryGetPointer<PhysicsBody2D>(entity, out var physicsBody))
                {
                    // HARD FIX no gravity on the physics body during knockback
                    physicsBody->GravityScale = FP._0;
                    
                    // Generic timer used for gravity (to don't apply gravity first few ms)
                    inKnockback->Timer += f.DeltaTime;
                    
                    var knockbackData = f.FindAsset<KnockbackDataContainer>(f.RuntimeConfig.KnockbackDataContainer.Id);
                    
                    // Collisions will reset gravity and will "reflect" the velocity
                    if (f.Has<IsTopColliding>(entity) || f.Has<IsGroundColliding>(entity) ||
                        f.Has<IsLeftColliding>(entity) || f.Has<IsRightColliding>(entity))
                    {
                        inKnockback->Gravity = FP._0;

                        if (f.Has<IsTopColliding>(entity) || f.Has<IsGroundColliding>(entity))
                        {
                            inKnockback->Velocity.Y *= -knockbackData.CollisionMultiplier;
                        }
                        else
                        {
                            inKnockback->Velocity.X *= -knockbackData.CollisionMultiplier;
                        }
                    }

                    // Drag
                    FP drag = inKnockback->UKnockback ?
                            FP._0 : // No drag in ultimate knockback so we'll always KO someone
                            (knockbackData.DragBase + (inKnockback->Velocity.Magnitude * knockbackData.DragPerVelocity)) * f.DeltaTime;
                    inKnockback->Velocity = FPVector2.MoveTowards(inKnockback->Velocity, FPVector2.Zero, drag);

                    if (f.Has<IsGroundColliding>(entity) || f.Has<IsTopColliding>(entity) ||
                        f.Has<IsLeftColliding>(entity) || f.Has<IsRightColliding>(entity))
                    {
                        inKnockback->Gravity = FP._0;
                    }
                    
                    // Gravity only applied after small initial "no gravity" timeframe 
                    if (inKnockback->Timer >= FP._0_20)
                    {
                        inKnockback->Gravity -= knockbackData.Gravity * f.DeltaTime;
                    }
                    
                    // Set the calculated new velocity on the physics body
                    physicsBody->Velocity = inKnockback->Velocity + new FPVector2(FP._0, inKnockback->Gravity);
                }
            }
        }
    }
}