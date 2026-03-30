using Photon.Deterministic;

namespace Quantum.Systems.Player.Knockback
{
    public unsafe class KnockbackFlipSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var without = ComponentSet.Create<Dashing>();
            var filter = f.Filter<InKnockback, PhysicsBody2D, FlipDirection>(without);

            while (filter.NextUnsafe(out var entity, out var inKnockback, out var physicsBody2D, out var flipDirection))
            {
                var direction = physicsBody2D->Velocity.X;

                if (direction > FP._0 && flipDirection->IsFaceRight)
                {
                    flipDirection->IsFaceRight = false;
                }
                
                if (direction < FP._0 && !flipDirection->IsFaceRight)
                {
                    flipDirection->IsFaceRight = true;
                }
            }
        }
    }
}