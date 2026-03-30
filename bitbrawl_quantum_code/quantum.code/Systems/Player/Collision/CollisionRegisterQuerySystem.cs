using Photon.Deterministic;

namespace Quantum.Systems.Player.Collision
{
    public unsafe class CollisionRegisterQuerySystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var filter = f.Filter<PhysicsCollider2D, Transform2D>();

            while (filter.NextUnsafe(out var entity, out var collider, out var transform))
            {
                var origin = transform->Position + collider->Shape.Centroid;

                var x = collider->Shape.Box.Extents.X * FP._1_10;
                var y = collider->Shape.Box.Extents.Y * FP._1_05;

                var everythingMask = ~0;

                var options = QueryOptions.HitStatics;
                options |= QueryOptions.ComputeDetailedInfo;

                var newShape = Shape2D.CreateBox(new FPVector2(x, y), collider->Shape.Centroid, 0);
                var index = f.Physics2D.AddOverlapShapeQuery(origin, FP._0, newShape, everythingMask, options);

                f.AddOrGet<PlayerCollisionQuery>(entity, out var query);
                query->QueryIndex = index;
                query->Multipier = new FPVector2(FP._1_10, FP._1_05);
            }
        }
    }
}