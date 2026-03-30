using Photon.Deterministic;

namespace Quantum.Systems.Player.Dash
{
    public unsafe class DashPerformedSystem : SystemSignalsOnly, ISignalOnDashInputPerformed
    {
        public void OnDashInputPerformed(Frame f, EntityRef entity)
        {
            var without = ComponentSet.Create<DashBlocked, Grabbing, DashCooldown, Dashing>();
            Filter result = default;

            if (f.Unsafe.ComponentGetter<Filter>().TryGet(f, entity, &result, without))
            {
                var dashData = f.FindAsset<PlayerData>(result.Data->Value.Id).Dash;
                var direction = result.InputDirection->Value == FPVector2.Zero ? result.FlipDirection->IsFaceRight ? FPVector2.Right : FPVector2.Left : result.InputDirection->Value;
                var dashingComponent = new Dashing
                {
                    Direction = direction.Normalized,
                    Duration = dashData.Duration
                };

                f.Add(entity, dashingComponent);
            }
        }

        public struct Filter
        {
            public EntityRef Entity;
            public InputDirection* InputDirection;
            public FlipDirection* FlipDirection;
            public PlayerInitData* Data;
            public Transform2D* Transform;
        }
    }
}