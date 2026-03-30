using Photon.Deterministic;

namespace Quantum.Systems.Player.Dash
{
    public unsafe class DashCooldownSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var filter = f.Filter<DashCooldown>();

            while (filter.NextUnsafe(out var entity, out var dashCooldown))
            {
                dashCooldown->Value -= f.Global->DeltaTime;

                if (dashCooldown->Value <= FP._0)
                    f.Remove<DashCooldown>(entity);
            }
        }
    }
}