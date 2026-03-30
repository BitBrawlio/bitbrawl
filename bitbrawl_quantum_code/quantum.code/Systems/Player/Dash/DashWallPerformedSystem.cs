using Photon.Deterministic;

namespace Quantum.Systems.Player.Dash
{
    public unsafe class DashWallPerformedSystem : SystemSignalsOnly, ISignalOnDashInputPerformed
    {
        public void OnDashInputPerformed(Frame f, EntityRef entity)
        {
            var without = ComponentSet.Create<DashBlocked, DashCooldown, Dashing>();
            Filter result = default;

            if (f.Unsafe.ComponentGetter<Filter>().TryGet(f, entity, &result, without))
            {
                var dashData = f.FindAsset<PlayerData>(result.Data->Value.Id).Dash;
                var direction = result.Grabbing->IsRightColliding ? FPVector2.Left : FPVector2.Right;
                result.FlipDirection->IsFaceRight = !result.Grabbing->IsRightColliding;

                var dashingComponent = new Dashing
                {
                    Duration = dashData.Duration,
                    Direction = direction
                };

                f.Add(entity, dashingComponent);
            }
        }

        public struct Filter
        {
            public EntityRef Entity;
            public Grabbing* Grabbing;
            public FlipDirection* FlipDirection;
            public PlayerInitData* Data;
        }
    }
}