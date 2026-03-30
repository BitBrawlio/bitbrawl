using System;
using System.Collections.Generic;
using System.Linq;
using Photon.Deterministic;
using Quantum.Systems.Player.State.Layer;

namespace Quantum.Systems.Player.State
{
    public unsafe class PlayerModifiersSystem : SystemMainThread, 
        ISignalOnSetModifiers, 
        ISignalOnSetAllModifiers,
        ISignalOnSetAllModifiersExcept, 
        ISignalOnApplyModifiersDuration
    {
        private readonly List<BaseStateLayerHandler> _handlers = new();

        public PlayerModifiersSystem()
        {
            _handlers.Add(new DashLayer());
            _handlers.Add(new FlipLayer());
            _handlers.Add(new JumpLayer());
            _handlers.Add(new MovementLayer());
            _handlers.Add(new GravityLayer());
            _handlers.Add(new GrabbingLayer());
            _handlers.Add(new LightAtkLayer());
            _handlers.Add(new RightAtkLayer());
            _handlers.Add(new SpecialAtkLayer());
            _handlers.Add(new TakingDamageLayer());
            _handlers.Add(new KnockbackLayer());
        }

        public void OnSetModifiers(Frame f, EntityRef entity, StateActionFlag flag, QBoolean value)
        {
            Execute(f, entity, flag, value);
        }

        public void OnSetAllModifiers(Frame f, EntityRef entity, QBoolean value)
        {
            var flag = StateActionFlag.NONE;

            foreach (var targetFlag in Enum.GetValues(typeof(StateActionFlag)).Cast<StateActionFlag>())
                flag |= targetFlag;


            Execute(f, entity, flag, value);
        }

        public void OnSetAllModifiersExcept(Frame f, EntityRef entity, StateActionFlag exceptFlag, QBoolean value)
        {
            var flag = StateActionFlag.NONE;

            foreach (var targetFlag in Enum.GetValues(typeof(StateActionFlag)).Cast<StateActionFlag>())
            {
                if (exceptFlag.HasFlag(targetFlag))
                    continue;

                flag |= targetFlag;
            }

            Execute(f, entity, flag, value);
        }

        public void OnApplyModifiersDuration(Frame f, EntityRef entity, StateActionFlag flags, FP duration)
        {
            if (f.Unsafe.TryGetPointer<ModifiersPool>(entity, out var playerModifiers))
            {
                var list = f.ResolveList(playerModifiers->Modifiers);
                Execute(f, entity, flags, true);

                list.Add(new ModifierDuration
                {
                    Modifier = flags,
                    Duration = duration
                });
            }
        }

        private void Execute(Frame f, EntityRef entity, StateActionFlag flagModifier, QBoolean isBlocked)
        {
            if (!f.Unsafe.TryGetPointer<PlayerStatus>(entity, out var status))
                return;

            foreach (var handler in _handlers)
                handler.HandleRequest(f, entity, status, flagModifier, isBlocked);
        }

        public override void Update(Frame f)
        {
            var filter = f.Filter<ModifiersPool>();

            while (filter.NextUnsafe(out var entity, out var modifiers))
            {
                var mods = f.ResolveList(modifiers->Modifiers);

                for (var i = mods.Count - 1; i >= 0; i--)
                {
                    var mod = mods[i];
                    mod.Duration -= f.Global->DeltaTime;
                    mods[i] = mod;

                    if (mod.Duration <= FP._0)
                    {
                        Execute(f, entity, mod.Modifier, false);
                        mods.Remove(mod);
                    }
                }
            }
        }
    }
}