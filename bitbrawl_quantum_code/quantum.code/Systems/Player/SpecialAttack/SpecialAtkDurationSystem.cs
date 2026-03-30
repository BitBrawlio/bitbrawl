using Photon.Deterministic;

namespace Quantum.Systems.Player.SpecAttack
{
    public unsafe class SpecialAtkDurationSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            foreach (var (entity, specialAtk) in f.Unsafe.GetComponentBlockIterator<SpecialAttack>())
            {
                specialAtk->Duration -= f.Global->DeltaTime;

                if (specialAtk->Duration <= FP._0)
                    f.Remove<SpecialAttack>(entity);
            }
        }
    }
}