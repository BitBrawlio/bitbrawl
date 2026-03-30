using Photon.Deterministic;

namespace Quantum.Systems.Core
{
    public unsafe class PrefabSpawnerSystem : SystemMainThread, ISignalOnSpawnPrototype,
        ISignalOnSpawnPrototypeAutoDestroy
    {
        public override void Update(Frame f)
        {
            foreach (var (entity, autoDestroy) in f.Unsafe.GetComponentBlockIterator<AutoDestroy>())
            {
                autoDestroy->Timer -= f.Global->DeltaTime;

                if (autoDestroy->Timer <= FP._0)
                    f.Destroy(entity);
            }
        }

        public void OnSpawnPrototype(Frame f, PrototypeContainer data, FPVector2 position)
        {
            var entity = f.Create(data.Prototype);

            if (f.Unsafe.TryGetPointer<Transform2D>(entity, out var transform))
            {
                transform->Position = position + data.Offset;
                GameplayUtilities.SetRotation(f, entity, data.Rotation);
            }
        }

        public void OnSpawnPrototypeAutoDestroy(Frame f, PrototypeContainer data, FPVector2 position, FP destroyTime)
        {
            var entity = f.Create(data.Prototype);

            if (f.Unsafe.TryGetPointer<Transform2D>(entity, out var transform))
            {
                transform->Position = position + data.Offset;
                GameplayUtilities.SetRotation(f, entity, data.Rotation);
            }

            f.Add(entity, new AutoDestroy { Timer = destroyTime });
        }
    }
}