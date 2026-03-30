using System;
using Photon.Deterministic;
using Quantum;
using UnityEngine;
using Zenject;
using Input = Quantum.Input;

namespace Gameplay.Game.Player
{
    public class PlayerInputService : IInitializable, IDisposable , ITickable
    {
        private const string HORIZONTAL_AXIS = "Horizontal";
        private const string VERTICAL_AXIS = "Vertical";
        
        public readonly InputTrigger _jumpTrigger = new();
        private readonly InputTrigger _dashTrigger = new();
        private readonly InputTrigger _lightAttackTrigger = new();
        private readonly InputTrigger _rightAttackTrigger = new();
        private readonly InputTrigger _specialAttackTrigger = new();

        private DispatcherSubscription _dispatcher;
        
        public void Initialize()
        {
            QuantumCallback.Subscribe<CallbackPollInput>(this, PollInput);
        }

        public void Dispose()
        {
            QuantumCallback.UnsubscribeListener(this);
        }
        
        public void Tick()
        {
            if(PlayerAdvancedInput.Instance.JumpPressed())
                _jumpTrigger.Register();

            if (PlayerAdvancedInput.Instance.DashPressed())
                _dashTrigger.Register();

            if (PlayerAdvancedInput.Instance.LightAttackPressed())
                _lightAttackTrigger.Register();

            if (PlayerAdvancedInput.Instance.HeavyAttackPressed())
                _rightAttackTrigger.Register();

            if (PlayerAdvancedInput.Instance.SpecialAttackPressed())
                _specialAttackTrigger.Register();
        }

        private void PollInput(CallbackPollInput callback)
        {
            var input = new Input();

            float x = 0f;
            float y = 0f;

            #if UNITY_ANDROID || UNITY_IOS
            x = PlayerAdvancedInput.Instance.horizontalMovement;
            y = PlayerAdvancedInput.Instance.verticalMovement;
            #else
             //x = UnityEngine.Input.GetAxisRaw(HORIZONTAL_AXIS);
             //y = UnityEngine.Input.GetAxisRaw(VERTICAL_AXIS);

            if(x == 0)
            {
                x = PlayerAdvancedInput.Instance.GetHorizontalMovement();
            }
            
            if (y == 0)
            {
                y = PlayerAdvancedInput.Instance.GetVerticalMovement();
            }
#endif

#if UNITY_EDITOR //Force editor to get Input Axis.
            if (x == 0)
            {
                x = PlayerAdvancedInput.Instance.GetHorizontalMovement();
            }

            if (y == 0)
            {
                y = PlayerAdvancedInput.Instance.GetVerticalMovement();
            }
#endif

#if UNITY_STANDALONE_WIN //Force windows to get Input Axis.
            if(x == 0)
            {
                x = PlayerAdvancedInput.Instance.GetHorizontalMovement();
            }
            
            if (y == 0)
            {
                y = PlayerAdvancedInput.Instance.GetVerticalMovement();
            }
#endif

#if UNITY_WEBGL
            if (x == 0)
            {
                x = PlayerAdvancedInput.Instance.GetHorizontalMovement();
            }

            if (y == 0)
            {
                y = PlayerAdvancedInput.Instance.GetVerticalMovement();
            }
#endif
            
            if (x > 0)
                input.Flag |= InputFlag.Right;
            if (x < 0)
                input.Flag |= InputFlag.Left;

            if (y > 0)
                input.Flag |= InputFlag.Up;
            if (y < 0)
                input.Flag |= InputFlag.Down;

            if (_jumpTrigger.Has())
                _jumpTrigger.Use(ref input.Flag, InputFlag.Jump);

            if (_dashTrigger.Has())
                _dashTrigger.Use(ref input.Flag, InputFlag.Dash);

            if (_lightAttackTrigger.Has())
                _lightAttackTrigger.Use(ref input.Flag, InputFlag.LightAttack);

            if (_rightAttackTrigger.Has())
                _rightAttackTrigger.Use(ref input.Flag, InputFlag.HeavyAttack);

            if (_specialAttackTrigger.Has())
                _specialAttackTrigger.Use(ref input.Flag, InputFlag.SpecialAttack);

            callback.SetInput(input, DeterministicInputFlags.Repeatable);
        }
        
        public class InputTrigger
        {
            private bool _trigger;

            public void Register()
            {
                _trigger = true;
            }

            public bool Has()
            {
                return _trigger;
            }
            
            public void Use(ref InputFlag input, InputFlag flag)
            {
                _trigger = false;
                input |= flag;
            }
        }
    }
}