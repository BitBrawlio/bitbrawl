namespace Quantum.Systems.Player.Descent
{
    public unsafe class DescentPerformedSystem : SystemSignalsOnly, ISignalOnDescentInputPerformed
    {
        public void OnDescentInputPerformed(Frame f, EntityRef entity)
        {
            if (f.Unsafe.TryGetPointer<IsGroundColliding>(entity, out var groundCollider))
            {
                f.Signals.OnRequestDescentEntity(entity);
            }
        }
    }
}