using Photon.Deterministic;

namespace Quantum.Systems.Player.Grab
{
    public unsafe class GrabbingCheckerSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var without = ComponentSet.Create<InKnockback>();
            var filter = f.Filter<PhysicsBody2D, Transform2D, PhysicsCollider2D, PlayerCollisionQuery>(without);

            while (filter.NextUnsafe(out var entity, out var rigidbody, out var transform, out var collider,
                       out var query))
            {
                if (rigidbody->Velocity.Y > FP._0 || GameplayUtilities.IsLayerIgnoreDynamicMask(f, collider->Layer))
                {
                    f.Remove<CanGrabbing>(entity);
                    continue;
                }
                
                var canGrabbing = false;
                var isRight = false;
                var hits = f.Physics2D.GetQueryHits(query->QueryIndex);

                var origin = transform->Position + collider->Shape.Centroid;
                var targetY = (collider->Shape.Box.Extents.Y * query->Multipier.Y) * FP._0_50; //magic number for Y
                var boundsY = new FPVector2(origin.Y - targetY, origin.Y + targetY);

                for (var i = 0; i < hits.Count; i++)
                {
                    var hit = hits[i];

                    if (hit.Point.Y > boundsY.Y || hit.Point.Y < boundsY.X)
                        continue;

                    var tagCollider = hit.GetStaticData(f).Tag;

                    if (tagCollider != f.RuntimeConfig.SlidingPlatformTag)
                        continue;

                    var transformDirection = transform->TransformDirection(hit.Normal);
                    var roundedX = FPMath.RoundToInt(transformDirection.X);
                    var roundedY = FPMath.RoundToInt(transformDirection.Y);
                    var dir = new FPVector2(-roundedX, -roundedY);

                    if (dir == FPVector2.Left || dir == FPVector2.Right)
                    {
                        canGrabbing = true;
                        isRight = dir == FPVector2.Right;
                        break;
                    }
                }

                if (canGrabbing)
                {
                    var component = new CanGrabbing { IsRightCollider = isRight };
                    f.Add(entity, component);
                }
                else
                {
                    f.Remove<CanGrabbing>(entity);
                }
            }
        }
    }
}