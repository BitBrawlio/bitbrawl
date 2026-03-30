namespace Quantum.Systems
{
    public unsafe class SpecialGhoulExecuteSystem : SystemSignalsOnly, ISignalOnSpecialAtkExecute
    {
        public void OnSpecialAtkExecute(Frame f, EntityRef entity)
        {
            Filter result = default;

            if (f.Unsafe.ComponentGetter<Filter>().TryGet(f, entity, &result) &&
                result.SelectedCharacter->Value == CharacterType.Ghoul)
            {
                var data = f.FindAsset<GhoulSpecialAttackData>(result.SpecialAttack->Asset.Id);

                var barrelEntity = f.Create(data.Prefab);
                f.Unsafe.TryGetPointer<Transform2D>(barrelEntity, out var barrelTransform);

                var distance = result.FlipDirection->IsFaceRight ? data.DistanceSpawn : -data.DistanceSpawn;

                barrelTransform->Position = result.Transform->Position + data.PrefabOffset;
                barrelTransform->Position.X += distance;

                var barrelComponent = new GhoulBarrel
                {
                    Caster = entity,
                    Damage = data.Damage,
                    ExplosionFX = data.ExplosionFx,
                    ExplosionRadius = data.Radius,
                    ExplosionTimer = data.ExplosionTime,
                    KnockbackForce = data.KnockbackForce,
                    YSphereCastOffset = data.YSphereCastOffset,
                    ExplosionSFX = data.Sfx.Explosion
                };

                f.Add(barrelEntity, barrelComponent);
                f.Signals.PerformSoundClip(data.Sfx.Shot, false);
            }
        }

        public struct Filter
        {
            public EntityRef Entity;
            public SelectedCharacter* SelectedCharacter;
            public SpecialAttack* SpecialAttack;
            public Transform2D* Transform;
            public FlipDirection* FlipDirection;
        }
    }
}