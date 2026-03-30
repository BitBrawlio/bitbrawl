using Photon.Deterministic;

namespace Quantum.Systems.SFX
{
    public class SFXDelayPlaySystem : SystemMainThread
    {
        public override unsafe void Update(Frame f)
        {
            var filter = f.Filter<ClipPlayDelay>();

            while (filter.NextUnsafe(out var entity, out var delay))
            {
                if (!f.Exists(entity))
                {
                    continue;
                }

                delay->Value -= f.Global->DeltaTime;

                if (delay->Value <= FP._0)
                {
                    f.Remove<ClipPlayDelay>(entity);
                    f.Signals.PlaySFX(entity);
                }
            }
        }
    }
}