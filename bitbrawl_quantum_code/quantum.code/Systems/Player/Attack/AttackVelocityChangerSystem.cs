using Photon.Deterministic;

namespace Quantum.Systems.Player.Attack
{
    /**
     * Moves the character during the execution of an attack by using the ActionData.AttackVelocity, a better name would have been MoveVelocity
     */
    public unsafe class AttackVelocityChangerSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var filter = f.Filter<RegularAttack, PhysicsBody2D, FlipDirection>();
            while (filter.NextUnsafe(out var entity, out var regularAttack, out var physicsBody2D, out var flipDirection))
            {
                var actionData = f.FindAsset<AttackAction>(regularAttack->ActionAsset.Id);

                var normalizedTime = regularAttack->CurTime / regularAttack->TotalDuration;
                var velocity = actionData.AttackVelocity;
                var velocityX = velocity.X.Curve.Evaluate(normalizedTime) * velocity.X.Multiplier;
                var velocityY = velocity.Y.Curve.Evaluate(normalizedTime) * velocity.Y.Multiplier;
                
                // rigidbody->Velocity = new FPVector2(flipDirection->IsFaceRight ? velocityX : -velocityX, velocityY);   // Original
                physicsBody2D->Velocity = new FPVector2(flipDirection->IsFaceRight ? velocityX : -velocityX, physicsBody2D->Velocity.Y);  // Changed.
            }
        }
    }
}