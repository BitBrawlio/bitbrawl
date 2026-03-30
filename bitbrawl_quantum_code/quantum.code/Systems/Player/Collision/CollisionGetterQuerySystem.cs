using System.Collections.Generic;
using Photon.Deterministic;
using Quantum.Physics2D;

namespace Quantum.Systems.Player.Collision
{
    /**
     * System to set the collider components on the entity: IsGroundColliding, IsRightColliding, IsLeftColliding, IsTopColliding
     */
    public unsafe class CollisionGetterQuerySystem : SystemMainThread, ISignalOnPlayerMaskChanged
    {
        private const float SKIN_WIDTH = 0.025f;

        public override void Update(Frame f)
        {
            var filter = f.Filter<PlayerLink, PlayerCollisionQuery, Transform2D, PhysicsCollider2D>();

            while (filter.NextUnsafe(out var entity, out var playerLink, out var query, out var transform, out var collider))
            {
                if (GameplayUtilities.IsLayerIgnoreDynamicMask(f, collider->Layer))
                {
                    f.AddOrGet<PlayerCollision>(entity, out var playerCollision);
                    playerCollision->IsGround = false;
                    playerCollision->IsLeft = false;
                    playerCollision->IsRight = false;
                    playerCollision->IsTop = false;

                    f.Remove<IsGroundColliding>(entity);
                    f.Remove<IsRightColliding>(entity);
                    f.Remove<IsLeftColliding>(entity);
                    f.Remove<IsTopColliding>(entity);
                    continue;
                }

                var collisions = new Dictionary<FPVector2, bool>
                {
                    { FPVector2.Down, false },
                    { FPVector2.Right, false },
                    { FPVector2.Left, false },
                    { FPVector2.Up, false }
                };

                HitCollection hits = f.Physics2D.GetQueryHits(query->QueryIndex);

                for (var i = 0; i < hits.Count; i++)
                {
                    var hit = hits[i];

                    var transformDirection = transform->TransformDirection(hit.Normal);
                    var roundedX = FPMath.RoundToInt(transformDirection.X);
                    var roundedY = FPMath.RoundToInt(transformDirection.Y);
                    var dir = new FPVector2(-roundedX, -roundedY);
                    
                    if (collisions.ContainsKey(dir))
                    {
                        collisions[dir] = true;
                    }
                }
                
                // Overwrites on the "moving opposite to" direction
                if (f.Has<PhysicsBody2D>(entity)) {
                    
                    // Right not true
                    if (f.Get<PhysicsBody2D>(entity).Velocity.X < -FP._0_05)
                        collisions[FPVector2.Right] = false;
                    
                    // Left not true
                    if (f.Get<PhysicsBody2D>(entity).Velocity.X > FP._0_05)
                        collisions[FPVector2.Left] = false;
                    
                    // Up not true
                    if (f.Get<PhysicsBody2D>(entity).Velocity.Y < -FP._0_05)
                        collisions[FPVector2.Up] = false;
                    
                    // Grounded not true
                    if (f.Get<PhysicsBody2D>(entity).Velocity.Y > FP._0_05)
                        collisions[FPVector2.Down] = false;
                    // Additional logic to prevent us hovering just slightly on edges due to quantum colliders 
                    else
                    {
                        FPVector2[] bottoms = new[] {
                            transform->Position + new FPVector2(collider->Shape.Centroid.X - collider->Shape.Box.Extents.X - FP.FromFloat_UNSAFE(SKIN_WIDTH), collider->Shape.Centroid.Y - (collider->Shape.Box.Extents.Y - FP.FromFloat_UNSAFE(SKIN_WIDTH))),
                            transform->Position + new FPVector2(collider->Shape.Centroid.X + collider->Shape.Box.Extents.X + FP.FromFloat_UNSAFE(SKIN_WIDTH), collider->Shape.Centroid.Y - (collider->Shape.Box.Extents.Y - FP.FromFloat_UNSAFE(SKIN_WIDTH)))
                        };
                        foreach (var bottom in bottoms)
                        {
                            var hitLeft = f.Physics2D.Raycast(bottom, FPVector2.Down, FP.FromFloat_UNSAFE(SKIN_WIDTH) * FP._2, ~0, QueryOptions.HitStatics);
                            if (hitLeft.HasValue)
                            {
                                collisions[FPVector2.Down] = true;
                            }
                        }
                    }
                }
                
                // We're saving our collisions in a PlayerCollision component
                f.AddOrGet<PlayerCollision>(entity, out var collision);

                // Set the component information based on the "collisions" 2d array
                collision->IsGround = collisions[FPVector2.Down];
                collision->IsRight = collisions[FPVector2.Right];
                collision->IsLeft = collisions[FPVector2.Left];
                collision->IsTop = collisions[FPVector2.Up];
                
                f.AddOrRemove<IsGroundColliding>(entity, collisions[FPVector2.Down]);
                f.AddOrRemove<IsRightColliding>(entity, collisions[FPVector2.Right]);
                f.AddOrRemove<IsLeftColliding>(entity, collisions[FPVector2.Left]);
                f.AddOrRemove<IsTopColliding>(entity, collisions[FPVector2.Up]);
            }
        }

        public void OnPlayerMaskChanged(Frame f, EntityRef entity, int targetMask)
        {
            if (GameplayUtilities.IsLayerIgnoreDynamicMask(f, targetMask))
            {
                f.AddOrGet<PlayerCollision>(entity, out var ignoreCollision);
                ignoreCollision->IsGround = false;
                ignoreCollision->IsLeft = false;
                ignoreCollision->IsRight = false;
                ignoreCollision->IsTop = false;

                f.Remove<IsGroundColliding>(entity);
                f.Remove<IsRightColliding>(entity);
                f.Remove<IsLeftColliding>(entity);
                f.Remove<IsTopColliding>(entity);
            }
        }
    }
}