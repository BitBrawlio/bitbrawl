using System;
using UnityEngine;
using Zenject;

namespace Core.Patterns.Templates.State
{
    public abstract class BaseStateMono<T> : MonoBehaviour, IState<T> where T : Enum
    {
        [Inject]
        public IStateMachine<T> StateMachine { get; private set; }

        public virtual void Enter()
        {
        }

        public virtual void Tick()
        {
        }

        public virtual void Exit()
        {
        }
    }
}