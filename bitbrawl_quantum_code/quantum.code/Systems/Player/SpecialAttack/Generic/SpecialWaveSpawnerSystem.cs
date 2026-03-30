using Photon.Deterministic;

namespace Quantum.Systems
{
    public unsafe class SpecialWaveSpawnerSystem : SystemMainThread
    {
        public override void Update(Frame f)
        {
            var filter = f.Filter<SpecialWaveSpawner>();

            while (filter.NextUnsafe(out var entity, out var spawner))
            {
                spawner->RemainsTime -= f.Global->DeltaTime;

                if (spawner->RemainsTime <= FP._0)
                {
                    if (spawner->CurrentWave >= spawner->TotalWaves)
                    {
                        f.Remove<SpecialWaveSpawner>(entity);
                        continue;
                    }

                    SpawnWave(f, entity, spawner);
                    spawner->CurrentWave++;
                    spawner->OffsetMultipier += FP._1;
                    spawner->RemainsTime = spawner->TotalTime;
                }
            }
        }

        private void SpawnWave(Frame f, EntityRef entity, SpecialWaveSpawner* spawner)
        {
            var data = f.FindAsset<GenericSpecialAttackData>(spawner->Asset.Id);

            var waveEntity = f.Create(data.Prefab);

            var waveData = data.Waves[spawner->CurrentWave];

            var waveComponent = new SpecialWave
            {
                // Generic wave data
                Caster = entity,
                LifeTime = data.Lifetime,
                
                // Attack
                Damage = waveData.Damage,
                KnockbackForce = waveData.KnockbackForce,
                
                // Knockback
                KnockbackEnabled = waveData.KnockbackEnabled,
                KnockbackDirection = waveData.KnockbackDirection,
                KnockbackBase = waveData.KnockbackBase,
                KnockbackScale = waveData.KnockbackScale
            };

            f.AddOrGet<Transform2D>(waveEntity, out var waveTransform);

            var offset = data.PrefabOffset;
            offset.X += data.WaveDistanceOffset * spawner->OffsetMultipier;
            offset = new FPVector2(spawner->IsFaceRight ? offset.X : -offset.X, offset.Y);

            waveTransform->Position = spawner->Position + offset;
            waveTransform->Rotation = data.PrefabRotation;

            f.Add(waveEntity, waveComponent);

            f.Unsafe.TryGetPointer<PhysicsCollider2D>(waveEntity, out var collider);
            collider->Layer = GameplayUtilities.GetProjectileLayerIndex(f, entity);
        }
    }
}