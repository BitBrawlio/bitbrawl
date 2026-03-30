using Photon.Deterministic;

#pragma warning disable CS0649

namespace Quantum.Systems.Player
{
    public unsafe class PlayerRespawnSystem : SystemSignalsOnly, ISignalOnNeedToRespawn
    {
        public void OnNeedToRespawn(Frame f, EntityRef entity)
        {
            Filter result = default;

            if (!f.Unsafe.ComponentGetter<Filter>().TryGet(f, entity, &result))
                return;

            var initData = f.FindAsset<PlayerData>(result.Data->Value.Id);
            var respawnData = initData.Respawn;
            var duration = respawnData.InvulnerabilityDuration;

            result.Body->Enabled = true;
            result.Body->Velocity = FPVector2.Zero;  
            result.Transform->Position = result.SpawnPosition->Position;
            result.Health->Current = initData.Health.Health;
            result.Collider->Layer = GameplayUtilities.GetPlayerLayerIndex(f, entity);
            f.AddOrGet<Invulnerable>(entity, out var inv);
            f.AddOrGet<InvulnerableDuration>(entity, out var invDuration);
            invDuration->Timer = duration;
            
            GameplayUtilities.SetRotation(f, entity, FP._0);

            f.Signals.OnSetAllModifiers(entity, false);
            f.Signals.OnPerformPrefabSpawn(result.Transform->Position, respawnData.Vfx.Respawn, FPVector2.Zero);
            f.Signals.PerformSoundClip(respawnData.Sfx.Respawn, false);
            f.Events.OnCharacterRespawn(entity);
            f.Remove<DeathTag>(entity);
        }

        private struct Filter
        {
            public EntityRef Entity;
            public Transform2D* Transform;
            public PhysicsBody2D* Body;
            public SpawnPosition* SpawnPosition;
            public PhysicsCollider2D* Collider;
            public PlayerInitData* Data;
            public Quantum.Health* Health;
        }
    }
}