namespace Quantum.Systems.Player.State
{
    public unsafe class PlayerMaskHandlerSystem : SystemSignalsOnly, ISignalOnPlayerMaskChangeRequest
    {
        public void OnPlayerMaskChangeRequest(Frame f, EntityRef entity, int targetMask)
        {
            if (f.Unsafe.TryGetPointer<PhysicsCollider2D>(entity, out var collider))
            {
                collider->Layer = targetMask;
                f.Signals.OnPlayerMaskChanged(entity, targetMask);
            }
        }
    }
}