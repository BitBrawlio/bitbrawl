using Photon.Deterministic;

namespace Quantum.Systems.Player.SpecAttack
{
    public unsafe class SpecialAtkPerformSystem : SystemSignalsOnly, ISignalOnSpecialAttackInputPerformed
    {
        public void OnSpecialAttackInputPerformed(Frame f, EntityRef entity)
        {
            var without = ComponentSet.Create<SpecialAtkBlocked, RegularAttack, SpecialAtkCast, SpecialAttack, SpecialAtkCooldown, Grabbing>();

            if (f.TryGetPointers<PlayerInitData, PhysicsBody2D>(entity, out var data, out var rigidbody, without))
            {
                var playerData = f.FindAsset<PlayerData>(data->Value.Id);
                var specAtkData = f.FindAsset<SpecialAttackData>(playerData.Attack.SpecialAttack.Id);

                rigidbody->Velocity = FPVector2.Zero; 

                var withoutFlag = StateActionFlag.Jump;
                withoutFlag |= StateActionFlag.Dash;
                withoutFlag |= StateActionFlag.TakingDamage;
                withoutFlag |= StateActionFlag.Knockback;
                f.Signals.OnSetAllModifiersExcept(entity, withoutFlag, true);

                var specAtkCastComponent = new SpecialAtkCast
                {
                    Timer = specAtkData.CastTime
                };

                f.Add(entity, specAtkCastComponent);
            }
        }
    }
}