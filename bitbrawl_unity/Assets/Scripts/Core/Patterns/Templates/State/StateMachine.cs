using System;
using Zenject;

namespace Core.Patterns.Templates.State
{
    public interface IStateMachine<T> where T : Enum
    {
        public void Switch(T state);
    }

    public abstract class BaseStateMachine<T> : IStateMachine<T>, IInitializable, ITickable where T : Enum
    {
        public IState<T> CurState;

        public void Switch(T state)
        {
            var newState = GetState(state);

            if (CurState != null && CurState == newState)
                return;

            CurState?.Exit();
            CurState = newState;
            CurState.Enter();
        }

        public abstract void Initialize();
        protected abstract IState<T> GetState(T state);

        public void Tick()
        {
            CurState?.Tick();
        }
    }
}