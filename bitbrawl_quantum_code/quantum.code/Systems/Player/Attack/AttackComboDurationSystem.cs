using Photon.Deterministic;

namespace Quantum.Systems.Player.Attack
{
    public unsafe class AttackComboDurationSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var filter = f.Filter<ComboTimer>();

            while (filter.NextUnsafe(out var entity, out var comboTimer))
            {
                comboTimer->Timer -= f.Global->DeltaTime;

                if (comboTimer->Timer <= FP._0)
                {
                    f.Remove<ComboTimer>(entity);
                    f.Remove<ComboCounter>(entity);
                }
            }
        }
    }
}