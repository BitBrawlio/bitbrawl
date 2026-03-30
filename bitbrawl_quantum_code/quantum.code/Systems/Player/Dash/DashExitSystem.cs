namespace Quantum.Systems.Player.Dash
{
    public unsafe class DashExitSystem : SystemSignalsOnly, ISignalOnComponentRemoved<Dashing>
    {
        public void OnRemoved(Frame f, EntityRef entity, Dashing* component)
        {
            Filter result = default;

            if (f.Unsafe.ComponentGetter<Filter>().TryGet(f, entity, &result))
            {
                var dashData = f.FindAsset<PlayerData>(result.Data->Value.Id).Dash;

                result.Collider->Layer = GameplayUtilities.GetPlayerLayerIndex(f, entity);
                f.Signals.OnSetAllModifiers(entity, false);

                var cooldownComponent = new DashCooldown
                {
                    Value = dashData.DashCooldown
                };

                f.Add(entity, cooldownComponent);
            }
        }

        public struct Filter
        {
            public EntityRef Entity;
            public PhysicsCollider2D* Collider;
            public PlayerInitData* Data;
        }
    }
}