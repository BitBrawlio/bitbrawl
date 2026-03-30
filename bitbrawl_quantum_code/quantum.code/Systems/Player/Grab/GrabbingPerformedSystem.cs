using Photon.Deterministic;

namespace Quantum.Systems.Player.Grab
{
    public unsafe class GrabbingPerformedSystem : SystemSignalsOnly, ISignalOnComponentAdded<CanGrabbing>
    {
        public void OnAdded(Frame f, EntityRef entity, CanGrabbing* component)
        {
            var without = ComponentSet.Create<Grabbing, GrabbingBlocked>();
            Filter result = default;

            if (f.Unsafe.ComponentGetter<Filter>().TryGet(f, entity, &result, without))
            {
                var grabbingData = f.FindAsset<PlayerData>(result.Data->Value.Id).WallSliding;

                var isRight = f.Has<IsRightColliding>(entity);
                result.FlipDirection->IsFaceRight = isRight;

                var grabbing = new Grabbing
                {
                    IsRightColliding = isRight,
                    PrevPosition = result.Transform->Position,
                    SlideSpeed = FP._0,
                    Time = FP._0
                };

                f.Add(entity, grabbing);

                f.Signals.PerformSoundClip(grabbingData.Sfx.Grabbing, false);
            }
        }

        public struct Filter
        {
            public EntityRef Entity;
            public Transform2D* Transform;
            public FlipDirection* FlipDirection;
            public PlayerInitData* Data;
        }
    }
}