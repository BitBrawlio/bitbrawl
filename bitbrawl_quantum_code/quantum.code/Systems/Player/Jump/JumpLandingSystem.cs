namespace Quantum.Systems.Player.Jump
{
    public unsafe class JumpLandingSystem : SystemSignalsOnly, 
        ISignalOnComponentAdded<IsGroundColliding>,
        ISignalOnComponentAdded<Grabbing>
    {
        public void OnAdded(Frame f, EntityRef entity, IsGroundColliding* component)
        {
            Landing(f, entity);
        }

        public void OnAdded(Frame f, EntityRef entity, Grabbing* component)
        {
            Landing(f, entity);
        }

        private void Landing(Frame f, EntityRef entity)
        {
            f.Remove<AirJumpsCount>(entity);
            f.Remove<JumpCooldown>(entity);
        }
    }
}