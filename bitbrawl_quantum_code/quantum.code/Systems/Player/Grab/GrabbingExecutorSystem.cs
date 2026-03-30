using Photon.Deterministic;

namespace Quantum.Systems.Player.Grab
{
    public unsafe class GrabbingExecutorSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var filter = f.Filter<PhysicsBody2D, Transform2D, Grabbing, PlayerInitData>();

            while (filter.NextUnsafe(out var entity, out var rigidbody, out var transform, out var grabbing,
                       out var data))
            {
                var grabbingData = f.FindAsset<PlayerData>(data->Value.Id).WallSliding;

                grabbing->Time += f.Global->DeltaTime;

                var duration = grabbing->Time / grabbingData.AccelerationDuration;

                grabbing->SlideSpeed = FPMath.Lerp(grabbing->SlideSpeed, -grabbingData.MaxSliddingSpeed,
                    grabbingData.EasingCurve.Evaluate(duration));

                var pos = transform->Position;

                rigidbody->Velocity = new FPVector2(rigidbody->Velocity.X, grabbing->SlideSpeed);

                var curDistance = (grabbing->PrevPosition - pos).Magnitude;

                if (curDistance > grabbingData.DistanceBetweenFX)
                {
                    //spawn FX
                    grabbing->PrevPosition = pos;
                }
            }
        }
    }
}