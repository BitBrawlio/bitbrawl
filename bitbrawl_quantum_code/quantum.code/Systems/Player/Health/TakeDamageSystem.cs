using Photon.Deterministic;
using Quantum.Core;

namespace Quantum.Systems.Player.Health
{
    public unsafe class TakeDamageSystem : SystemSignalsOnly, ISignalOnTakeDamage
    {
        public void OnTakeDamage(Frame f, int damage, EntityRef sourceEntity, EntityRef targetEntity, TakeDamageAttackType takeDamageAttackType)
        {
            var without = ComponentSet.Create<TakingDamageBlocked>();
            Filter result = default;

            if (f.Unsafe.ComponentGetter<Filter>().TryGet(f, targetEntity, &result, without))
            {
                var playerData = f.FindAsset<PlayerData>(result.Data->Value.Id);
                var healthData = playerData.Health;

                var curHealth = result.Health->Current;
                var newHealth = (FP)((curHealth - damage).Clamp(0, int.MaxValue));
                var maxHealth = (FP)healthData.Health;

                var percentage = ((newHealth - maxHealth) / maxHealth) * FP._100;
                var floorPercentage = FPMath.Floor(FPMath.Abs(percentage)).AsInt;

                result.Health->Current = newHealth.AsInt;
                result.DeathPercentage->Value = floorPercentage;

                f.Signals.OnTookDamage(damage, sourceEntity, targetEntity);
                f.Events.TakeDamage(targetEntity, damage, takeDamageAttackType);
            }
        }

        public struct Filter
        {
            public EntityRef Entity;
            public Quantum.Health* Health;
            public DeathPercentage* DeathPercentage;
            public PlayerInitData* Data;
        }
    }
}