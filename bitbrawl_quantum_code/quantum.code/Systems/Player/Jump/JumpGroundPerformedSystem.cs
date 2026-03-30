using Photon.Deterministic;

namespace Quantum.Systems.Player.Jump
{
    public unsafe class JumpGroundPerformedSystem : SystemSignalsOnly, ISignalOnJumpInputPerformed
    {
        public void OnJumpInputPerformed(Frame f, EntityRef entity)
        {
            var without = ComponentSet.Create<JumpBlocked, JumpCooldown, Grabbing, AirJumpsCount, InFlinchKnockback,InFlyingKnockback>();
            Filter result = default;
            
            if (f.Unsafe.ComponentGetter<Filter>().TryGet(f, entity, &result, without))
            {
                var jumpData = f.FindAsset<PlayerData>(result.Data->Value.Id).Jump;
            
                result.Rigidbody->Velocity = new FPVector2(result.Rigidbody->Velocity.X, jumpData.Force);
            
                f.Add(entity, new AirJumpsCount { Count = 1 });
                f.Add(entity, new JumpCooldown { Value = jumpData.DelayBetweenJumps });
            
                f.Signals.OnJumpExecuted(entity, JumpType.Ground);
            }
        }

        public struct Filter
        {
            public EntityRef Entity;
            public Transform2D* Transform;
            public PhysicsBody2D* Rigidbody;
            public IsGroundColliding* Colliding;
            public PlayerInitData* Data;
        }
    }
}