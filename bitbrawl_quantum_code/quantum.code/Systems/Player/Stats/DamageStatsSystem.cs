namespace Quantum.Systems.Player.Stats
{
    public unsafe class DamageStatsSystem : SystemSignalsOnly, ISignalOnTookDamage
    {
        public void OnTookDamage(Frame f, int damage, EntityRef source, EntityRef target)
        {
            var sourceStats = f.Unsafe.GetPointer<DamageStats>(source);
            var targetStats = f.Unsafe.GetPointer<DamageStats>(target);

            sourceStats->DealthDamage += damage;
            targetStats->ReceiveDamage += damage;
        }
    }
}