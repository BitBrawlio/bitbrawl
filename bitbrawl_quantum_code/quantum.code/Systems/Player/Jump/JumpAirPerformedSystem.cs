using Photon.Deterministic;

namespace Quantum.Systems.Player.Jump
{
    public unsafe class JumpAirPerformedSystem : SystemSignalsOnly, ISignalOnJumpInputPerformed
    {
        public void OnJumpInputPerformed(Frame f, EntityRef entity)
        {
            var without = ComponentSet.Create<JumpBlocked, IsGroundColliding, Grabbing, JumpCooldown, InFlinchKnockback, InFlyingKnockback>();
            Filter result = default;

            if (f.Unsafe.ComponentGetter<Filter>().TryGet(f, entity, &result, without))
            {
                var jumpData = f.FindAsset<PlayerData>(result.Data->Value.Id).Jump;

                f.AddOrGet<AirJumpsCount>(entity, out var airJumpsCount);

                if (airJumpsCount->Count >= jumpData.MaxAirJumps)
                    return;

                result.Body->Velocity = new FPVector2(result.Body->Velocity.X, jumpData.Force);

                airJumpsCount->Count++;
                f.Add(entity, new JumpCooldown { Value = jumpData.DelayBetweenJumps });

                f.Signals.OnJumpExecuted(entity, JumpType.Air);
            }
        }

        public struct Filter
        {
            public EntityRef Entity;
            public Transform2D* Transform;
            public PhysicsBody2D* Body;
            public PlayerInitData* Data;
        }
    }
}