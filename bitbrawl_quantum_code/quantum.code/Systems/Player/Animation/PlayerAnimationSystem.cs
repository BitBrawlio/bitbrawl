using System;
using Photon.Deterministic;
using Quantum.QTAnimatorSystem;

namespace Quantum.Systems.Player.Animation
{
    public unsafe class PlayerAnimationSystem : SystemMainThread, 
        ISignalOnComponentAdded<Grabbing>, ISignalOnComponentRemoved<Grabbing>, 
        ISignalOnComponentAdded<IsGroundColliding>, ISignalOnComponentRemoved<IsGroundColliding>,
        ISignalOnComponentAdded<Stun>, ISignalOnComponentRemoved<Stun>,
        ISignalOnComponentAdded<InFlinchKnockback>, ISignalOnComponentRemoved<InFlinchKnockback>,
        ISignalOnComponentAdded<InFlyingKnockback>, ISignalOnComponentRemoved<InFlyingKnockback>, 
        ISignalOnComponentAdded<Dashing>,       
        ISignalOnComponentAdded<RegularAttack>, 
        ISignalOnComponentAdded<SpecialAtkCast>, 
        ISignalOnJumpExecuted,
        ISignalOnTookDamage,
        ISignalOnPlayerFinishState
    {
        public void OnJumpExecuted(Frame f, EntityRef entity, JumpType type)
        {
            if (f.Unsafe.TryGetPointer<CustomAnimator>(entity, out var animator))
            {
                var state = type == JumpType.Ground ? PlayerAnimStates.JumpGround :
                    type == JumpType.Air ? PlayerAnimStates.JumpAir : PlayerAnimStates.JumpWall;

                CustomAnimator.ForcePlayState(f, entity, animator, (int)state);
            }
        }

        public void OnPlayerFinishState(Frame f, EntityRef entity, QBoolean win)
        {
            if (f.Unsafe.TryGetPointer<CustomAnimator>(entity, out var animator))
            {
                var state = win
                    ? PlayerAnimStates.Win
                    : PlayerAnimStates.Defeat;

                CustomAnimator.ForcePlayState(f, entity, animator, (int)state);
                CustomAnimator.SetTrigger(f, animator, (int)PlayerAnimParams.IsLose);
            }
        }

        public void OnTookDamage(Frame f, int damage, EntityRef source, EntityRef target)
        {
            if (f.Unsafe.TryGetPointer<CustomAnimator>(target, out var animator))
            {
                var state = f.Has<IsGroundColliding>(target)
                    ? PlayerAnimStates.TakeDamage
                    : PlayerAnimStates.TakeDamageAir;

                CustomAnimator.ForcePlayState(f, target, animator, (int)state);
            }
        }

        public void OnAdded(Frame f, EntityRef entity, Dashing* component)
        {
            if (f.Unsafe.TryGetPointer<CustomAnimator>(entity, out var animator))
                CustomAnimator.ForcePlayState(f, entity, animator, (int)PlayerAnimStates.Dash);
        }

        public void OnAdded(Frame f, EntityRef entity, Grabbing* component)
        {
            if (f.Unsafe.TryGetPointer<CustomAnimator>(entity, out var animator))
            {
                CustomAnimator.SetBoolean(f, animator, (int)PlayerAnimParams.WallSliding, true);
                CustomAnimator.ForcePlayState(f, entity, animator, (int)PlayerAnimStates.WallSlide);
            }
        }

        public void OnAdded(Frame f, EntityRef entity, SpecialAtkCast* component)
        {
            if (f.Unsafe.TryGetPointer<CustomAnimator>(entity, out var animator))
            {
                var state = f.Has<IsGroundColliding>(entity)
                    ? PlayerAnimStates.SpecialAttack
                    : PlayerAnimStates.SpecialAttackAir;

                CustomAnimator.ForcePlayState(f, entity, animator, (int)state);
            }
        }

        public void OnAdded(Frame f, EntityRef entity, InFlinchKnockback* component)
        {
            if (f.Unsafe.TryGetPointer<CustomAnimator>(entity, out var animator))
            {
                CustomAnimator.SetBoolean(f, animator, (int)PlayerAnimParams.FlinchKnockback, true);
                CustomAnimator.ForcePlayState(f, entity, animator, (int)PlayerAnimStates.FlinchKnockback);
            }
        }
        
        public void OnAdded(Frame f, EntityRef entity, InFlyingKnockback* component)
        {
            if (f.Unsafe.TryGetPointer<CustomAnimator>(entity, out var animator))
            {
                CustomAnimator.SetBoolean(f, animator, (int)PlayerAnimParams.FlyingKnockback, true);
                CustomAnimator.ForcePlayState(f, entity, animator, (int)PlayerAnimStates.FlyingKnockback);
            }
        }
        
        public void OnAdded(Frame f, EntityRef entity, IsGroundColliding* component)
        {
            if (f.Unsafe.TryGetPointer<CustomAnimator>(entity, out var animator))
                CustomAnimator.SetBoolean(f, animator, (int)PlayerAnimParams.IsGround, true);
        }

        public void OnAdded(Frame f, EntityRef entity, RegularAttack* component)
        {
            var actionData = f.FindAsset<AttackAction>(component->ActionAsset.Id);

            if (f.Unsafe.TryGetPointer<CustomAnimator>(entity, out var animator))
            {
                var state = (int)(PlayerAnimStates)Enum.Parse(typeof(PlayerAnimStates), actionData.StateName);
                CustomAnimator.ForcePlayState(f, entity, animator, state, FP._0);
            }
        }

        public void OnAdded(Frame f, EntityRef entity, Stun* component)
        {
            if (f.Unsafe.TryGetPointer<CustomAnimator>(entity, out var animator))
            {
                CustomAnimator.SetBoolean(f, animator, (int)PlayerAnimParams.Stun, true);

                var state = f.Has<IsGroundColliding>(entity) ? PlayerAnimStates.Stun : PlayerAnimStates.StunAir;
                CustomAnimator.ForcePlayState(f, entity, animator, (int)state);
            }
        }

        public void OnRemoved(Frame f, EntityRef entity, Grabbing* component)
        {
            if (f.Unsafe.TryGetPointer<CustomAnimator>(entity, out var animator))
                CustomAnimator.SetBoolean(f, animator, (int)PlayerAnimParams.WallSliding, false);
        }
        
        public void OnRemoved(Frame f, EntityRef entity, InFlinchKnockback* component)
        {
            if (f.Unsafe.TryGetPointer<CustomAnimator>(entity, out var animator))
                CustomAnimator.SetBoolean(f, animator, (int)PlayerAnimParams.FlinchKnockback, false);
        }

        public void OnRemoved(Frame f, EntityRef entity, InFlyingKnockback* component)
        {
            if (f.Unsafe.TryGetPointer<CustomAnimator>(entity, out var animator))
                CustomAnimator.SetBoolean(f, animator, (int)PlayerAnimParams.FlyingKnockback, false);
        }
        
        public void OnRemoved(Frame f, EntityRef entity, IsGroundColliding* component)
        {
            if (f.Unsafe.TryGetPointer<CustomAnimator>(entity, out var animator))
                CustomAnimator.SetBoolean(f, animator, (int)PlayerAnimParams.IsGround, false);
        }

        public void OnRemoved(Frame f, EntityRef entity, Stun* component)
        {
            if (f.Unsafe.TryGetPointer<CustomAnimator>(entity, out var animator))
                CustomAnimator.SetBoolean(f, animator, (int)PlayerAnimParams.Stun, false);
        }

        public override void Update(Frame f)
        {
            var filter = f.Filter<InputDirection, FlipDirection, CustomAnimator>();

            while (filter.NextUnsafe(out var entity, out var inputDirection, out var flipDirection, out var animator))
            {
                var direction = FPMath.Abs(inputDirection->Value.X);
                var velocity = direction * FP._2 - FP._1;

                CustomAnimator.SetFixedPoint(f, animator, (int)PlayerAnimParams.MoveVelocity, velocity);
            }
        }
    }
}