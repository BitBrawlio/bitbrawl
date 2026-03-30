using Photon.Deterministic;

namespace Quantum.Systems.Player.Jump
{
    public unsafe class JumpWallPerformedSystem : SystemSignalsOnly, ISignalOnJumpInputPerformed
    {
        public void OnJumpInputPerformed(Frame f, EntityRef entity)
        {
            var without = ComponentSet.Create<JumpBlocked, JumpCooldown, AirJumpsCount, InFlinchKnockback, InFlyingKnockback>();
            Filter result = default;

            if (f.Unsafe.ComponentGetter<Filter>().TryGet(f, entity, &result, without))
            {
                var jumpData = f.FindAsset<PlayerData>(result.Data->Value.Id).Jump;
                var directionOfJump = result.Grabbing->IsRightColliding ? FPVector2.Left : FPVector2.Right;

                result.Rigidbody->Velocity =
                    new FPVector2(directionOfJump.X * jumpData.JumpFromWallForceX, jumpData.JumpFromWallForceY);

                result.FlipDirection->IsFaceRight = result.Grabbing->IsRightColliding;
                f.Add(entity, new AirJumpsCount { Count = 1 });
                f.Add(entity, new JumpCooldown { Value = jumpData.DelayBetweenJumps });

                f.Signals.OnJumpExecuted(entity, JumpType.Wall);
            }
        }

        public struct Filter
        {
            public EntityRef Entity;
            public Grabbing* Grabbing;
            public PhysicsBody2D* Rigidbody;
            public PlayerInitData* Data;
            public FlipDirection* FlipDirection;
        }
    }
}