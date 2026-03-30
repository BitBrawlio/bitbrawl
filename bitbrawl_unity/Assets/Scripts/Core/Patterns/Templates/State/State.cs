using System;

namespace Core.Patterns.Templates.State
{
    public interface IState<T> where T : Enum
    {
        public IStateMachine<T> StateMachine { get; }

        public abstract void Enter();
        public abstract void Tick();
        public void Exit();
    }

    public abstract class BaseState<T> : IState<T> where T : Enum
    {
        public IStateMachine<T> StateMachine { get; }
        public abstract void Enter();
        public abstract void Tick();
        public abstract void Exit();

        public BaseState(IStateMachine<T> baseState)
        {
            StateMachine = baseState;
        }
    }
}