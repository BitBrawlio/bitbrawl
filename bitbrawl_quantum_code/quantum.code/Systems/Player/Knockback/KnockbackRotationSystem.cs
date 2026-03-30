using Photon.Deterministic;
using Quantum.Core;

namespace Quantum.Systems.Player.Knockback
{
    public class KnockbackRotationSystem : SystemMainThread
    {
        public override unsafe void Update(Frame f)
        {
            var filter = f.Filter<InKnockback, PhysicsBody2D, FlipDirection, Transform2D>();

            while (filter.NextUnsafe(out var entity, out var inKnockback, out var physicsBody, out var flipDirection, out var transform2D))
            {
                if (flipDirection->IsFaceRight)
                {
                    var angleDegrees = FPQuaternion.AngleAxis(
                        FPVector2.Scale(physicsBody->Velocity, -FPVector2.One).GetAngle(),
                        FPVector3.Forward);

                    var angleRadians = angleDegrees.AsEuler.Z * FP.Deg2Rad;

                    GameplayUtilities.SetRotation(f, entity, angleRadians);
                }

                if (!flipDirection->IsFaceRight)
                {
                    var angleDegrees = FPQuaternion.AngleAxis(
                        physicsBody->Velocity.GetAngle(),
                        FPVector3.Forward);

                    var angleRadians = angleDegrees.AsEuler.Z * FP.Deg2Rad;

                    GameplayUtilities.SetRotation(f, entity, angleRadians);
                }
            }
        }
    }
}