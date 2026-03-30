using System.Linq;
using Photon.Deterministic;

namespace Quantum.Systems.Player.Attack
{
    /**
     * Checks every frame if the RegularAttack hitboxes hit an enemy and apply the attack action in case it does
     */
    public unsafe class AttackHitboxCheckerSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var filter = f.Filter<RegularAttack, Transform2D, PhysicsCollider2D, FlipDirection>();
            
            while (filter.NextUnsafe(out var entity, out var regularAttack, out var transform, out var collider, out var flipDirection))
            {
                // Find the attack action containing all the information about the attack
                var action = f.FindAsset<AttackAction>(regularAttack->ActionAsset.Id);
                
                // Calculating the animator values to decide which hitbox should happen
                var normalizedTime = regularAttack->CurTime / regularAttack->TotalDuration;
                
                foreach (var hitbox in action.Hitboxes.Hitboxes)
                {
                    if (normalizedTime >= hitbox.FromTime && normalizedTime <= hitbox.ToTime)
                    {
                        // The center of the hitbox
                        var center = new FPVector2(transform->Position.X, transform->Position.Y - collider->Shape.Box.Extents.Y);
                        center += flipDirection->IsFaceRight ? hitbox.Data.Center : new FPVector2(-hitbox.Data.Center.X, hitbox.Data.Center.Y);
                        
                        // Size of quantum uses "extends" which is actually twice a "normal" size
                        var extents = new FPVector2(hitbox.Data.Size.X / FP._2, hitbox.Data.Size.Y / FP._2);
                        var shape = Shape2D.CreateBox(extents);
                        
                        // Debug
                        // Draw.Rectangle(center, extents * FP._2, FP._0, ColorRGBA.Magenta.SetA(75));
                        
                        // Mask for the query for the hits
                        var mask = GameplayUtilities.GetAllPlayerLayerMaskIndex(f);
                        var hits = f.Physics2D.OverlapShape(center, FP._0, shape, mask, QueryOptions.HitDynamics);
                        
                        // List of opponents already hit
                        var hitsOpponents = f.ResolveList(regularAttack->OpponentsId);

                        for (int i = 0; i < hits.Count; i++)
                        {
                            var hit = hits[i];
                            var hitEntity = hit.Entity;
                            
                            // When either self, already hit, invulnerable or when in same team we'll skip this hit
                            if (hitEntity == entity 
                                || hitsOpponents.Contains(hitEntity)
                                || f.Has<Invulnerable>(hitEntity)
                                || GameplayUtilities.IsSameTeam(f, entity, hitEntity))
                                continue;
                            
                            // Mark this opponent as hit
                            hitsOpponents.Add(hitEntity);
                            
                            // Take the damage 
                            TakeDamageAttackType takeDamageAttackType = action.ActionType == ActionType.Light ? TakeDamageAttackType.Light : TakeDamageAttackType.Heavy;
                            f.Signals.OnTakeDamage(action.HitEffects.Damage, entity, hitEntity, takeDamageAttackType);

                            // Zero-fy the hit entity velocity (can be overwritten by knockback)
                            if (f.Unsafe.TryGetPointer<PhysicsBody2D>(hitEntity, out var physicsBody))
                            {
                                physicsBody->Velocity = FPVector2.Zero;
                            }
                            
                            // Update the attack order
                            f.AddOrGet<LatestAttackData>(hitEntity, out var latestAttackData);
                            if (action.AttackOrderNumber == AttackOrderNumber.Attack1)
                                latestAttackData->LatestHitNumber = 1;
                            else if (action.AttackOrderNumber == AttackOrderNumber.Attack2)
                                latestAttackData->LatestHitNumber = 2;
                            else if (action.AttackOrderNumber == AttackOrderNumber.Attack3)
                                latestAttackData->LatestHitNumber = 3;
                            
                            // Attack stun blocks a lot of actions to allow for combo's of opponent
                            if (action.HitEffects.StunDuration > FP._0)
                            {
                               GameplayUtilities.SetInActionable(f, hitEntity, action.HitEffects.StunDuration);
                            }
                            
                            // Knockback must be enabled on the attack action and we'll need some components available on the hit entity to execute the knockback
                            if (action.Knockback.Enabled 
                                && f.TryGet<DeathPercentage>(hitEntity, out var deathPercentage)
                                && f.TryGet<PlayerInitData>(hitEntity, out var playerInitData))
                            {
                                // Facing based on attack direction + attacker facing direction
                                FPVector2 knockbackDirection = action.Knockback.KnockbackDirection.Normalized;
                                if (!flipDirection->IsFaceRight)
                                    knockbackDirection.X *= -FP._1;
                                
                                // Knockback values required for the formula
                                var knockbackData = f.FindAsset<KnockbackDataContainer>(f.RuntimeConfig.KnockbackDataContainer.Id);
                                var hitPlayerData = f.FindAsset<PlayerData>(playerInitData.Value.Id);
                                    
                                // Using knockback formula that uses death percentage, weight of characters, damage of attack and knockback values
                                FP damagePower = deathPercentage.Value / knockbackData.CurrentDamageDivider;
                                FP attackPower = (deathPercentage.Value * action.HitEffects.Damage) / knockbackData.AttackDamageDivider;
                                FP weightPower = knockbackData.WeightDivideOn / (hitPlayerData.General.Weight + knockbackData.WeightAdd);
                                FP knockbackPower = ((((damagePower + attackPower) * weightPower * knockbackData.GlobalScaling) 
                                                      + knockbackData.GlobalAdd) 
                                                     * action.Knockback.KnockbackScale) 
                                                    + action.Knockback.KnockbackBase;
                                    
                                f.Signals.OnKnockbackVerifyExecution(hitEntity, knockbackDirection, knockbackPower);
                            }
                            
                            // Stop animation pause (HitStop) when hit, MUST be at end because everything below can be interrupted (including knockback)
                            f.Signals.OnHitStop(entity, hitEntity, action.HitEffects.Damage);
                        }
                    }
                }
            }
        }
    }
}