using Photon.Deterministic;

namespace Quantum.Systems.Player.Dash
{
    public unsafe class DashEnterSystem : SystemSignalsOnly, ISignalOnComponentAdded<Dashing>
    {
        public void OnAdded(Frame f, EntityRef entity, Dashing* component)
        {
            Filter result = default;

            if (!f.Unsafe.ComponentGetter<Filter>().TryGet(f, entity, &result))
                return;

            GameplayUtilities.SetRotation(f, entity, FP._0);
            
            result.Collider->Layer = GameplayUtilities.GetPlayerIgnoreLayerIndex(f, entity);
            f.Signals.OnSetAllModifiers(entity, true);
        }

        public struct Filter
        {
            public EntityRef Entity;
            public Transform2D* Transform;
            public PhysicsCollider2D* Collider;
        }
    }
}