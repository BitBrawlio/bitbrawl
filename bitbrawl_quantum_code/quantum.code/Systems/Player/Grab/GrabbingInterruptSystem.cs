namespace Quantum.Systems.Player.Grab
{
    public unsafe class GrabbingInterruptSystem : SystemSignalsOnly, ISignalOnComponentRemoved<CanGrabbing>
    {
        public void OnRemoved(Frame f, EntityRef entity, CanGrabbing* component)
        {
            f.Remove<Grabbing>(entity);
        }
    }
}