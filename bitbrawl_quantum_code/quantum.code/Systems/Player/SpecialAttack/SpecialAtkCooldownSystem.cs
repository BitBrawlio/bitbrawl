using Photon.Deterministic;

namespace Quantum.Systems.Player.SpecAttack
{
    public unsafe class SpecialAtkCooldownSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            foreach (var (entity, timer) in f.Unsafe.GetComponentBlockIterator<SpecialAtkCooldown>())
            {
                timer->Value -= f.Global->DeltaTime;

                if (timer->Value <= FP._0)
                    f.Remove<SpecialAtkCooldown>(entity);
            }
        }
    }
}