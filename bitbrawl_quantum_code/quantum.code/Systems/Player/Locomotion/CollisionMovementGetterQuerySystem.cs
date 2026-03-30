using Photon.Deterministic;
using Quantum.Physics2D;

namespace Quantum.Systems.Player.Locomotion
{
    public unsafe class CollisionMovementGetterQuerySystem : SystemMainThread, ISignalOnPlayerMaskChanged
    {
        public override void Update(Frame f)
        {
            var filter = f.Filter<PlayerCollisionQuery, Transform2D, PhysicsCollider2D>();

            while (filter.NextUnsafe(out var entity, out var query, out var transform, out var collider))
            {
                if (GameplayUtilities.IsLayerIgnoreDynamicMask(f, collider->Layer))
                {
                    f.Remove<MovementCollision>(entity);
                    continue;
                }

                bool canMove = false;
                bool isRightMove = false;

                HitCollection hits = f.Physics2D.GetQueryHits(query->QueryIndex);

                for (int i = 0; i < hits.Count; i++)
                {
                    var hit = hits[i];

                    var transformDirection = transform->TransformDirection(hit.Normal);
                    var roundedX = FPMath.RoundToInt(transformDirection.X);
                    var roundedY = FPMath.RoundToInt(transformDirection.Y);
                    var dir = new FPVector2(-roundedX, -roundedY);

                    var pos = transform->Position;
                    var centerCollider = collider->Shape.Centroid;
                    var center = pos + centerCollider;

                    var max = center;
                    var min = center;
                    max.Y += collider->Shape.Box.Extents.Y;
                    min.Y -= collider->Shape.Box.Extents.Y;

                    if (hit.Point.Y < max.Y && hit.Point.Y > min.Y)
                    {
                        if (dir == FPVector2.Left)
                        {
                            canMove = true;
                            isRightMove = false;
                        }

                        if (dir == FPVector2.Right)
                        {
                            canMove = true;
                            isRightMove = true;
                        }
                    }
                }

                if (canMove)
                    f.Add(entity, new MovementCollision { IsCollidingRight = isRightMove });
                else
                    f.Remove<MovementCollision>(entity);
            }
        }
        
        public void OnPlayerMaskChanged(Frame f, EntityRef entity, int targetMask)
        {
            if (GameplayUtilities.IsLayerIgnoreDynamicMask(f, targetMask))
                f.Remove<MovementCollision>(entity);
        }
    }
}