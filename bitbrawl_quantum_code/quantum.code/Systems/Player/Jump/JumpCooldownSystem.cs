using Photon.Deterministic;

namespace Quantum.Systems.Player.Jump
{
    public unsafe class JumpCooldownSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var filter = f.Filter<JumpCooldown>();

            while (filter.NextUnsafe(out var e, out var jumpCooldown))
            {
                jumpCooldown->Value -= f.Global->DeltaTime;

                if (jumpCooldown->Value <= FP._0)
                    f.Remove<JumpCooldown>(e);
            }
        }
    }
}