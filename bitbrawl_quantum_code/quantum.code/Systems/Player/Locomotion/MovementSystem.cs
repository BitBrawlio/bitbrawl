using Photon.Deterministic;

namespace Quantum.Systems.Player.Locomotion
{
    public unsafe class MovementSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var without = ComponentSet.Create<MoveBlocked, InKnockback, HitStop>();
            var filter = f.Filter<PhysicsBody2D, InputDirection, PlayerCollision, PlayerInitData, PlayerLink>(without);

            while (filter.NextUnsafe(out var e, out var physicsBody, out var direction, out var collision, out var data, out var playerLink))
            {
                var moveData = f.FindAsset<PlayerData>(data->Value.Id).Move;

                var desiredVelocity = new FPVector2(direction->Value.X, FP._0) * moveData.MaxSpeed;

                if (f.Unsafe.TryGetPointer<MovementCollision>(e, out var movementCollision))
                {
                    desiredVelocity.X = (desiredVelocity.X > FP._0 && movementCollision->IsCollidingRight) ? FP._0 : (desiredVelocity.X < FP._0 && !movementCollision->IsCollidingRight) ? FP._0 : desiredVelocity.X;
                }

                var targetVelocity = physicsBody->Velocity;
                var acceleration = collision->IsGround ? moveData.MaxAcceleration : moveData.MaxAirAcceleration;
                var speedChange = acceleration * f.Global->DeltaTime;
                targetVelocity = FPVector2.MoveTowards(targetVelocity, desiredVelocity, speedChange);
                physicsBody->Velocity = new FPVector2(targetVelocity.X, physicsBody->Velocity.Y);
            }
        }
    }
}