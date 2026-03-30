using System;
using UnityEngine;
using Zenject;

namespace Core.Patterns.Templates.State
{
    public abstract class BaseStateMachineMono<T> : MonoBehaviour, IStateMachine<T>, IInitializable where T : Enum
    {
        public IState<T> CurState => _curState;

        protected IState<T> _curState;

        public abstract void Initialize();

        public void Switch(T state)
        {
            var newState = GetState(state);

            if (CurState != null)
            {
                if (CurState == newState)
                    return;

                CurState.Exit();
            }

            _curState = newState;
            _curState.Enter();
        }

        protected abstract IState<T> GetState(T state);
    }
}