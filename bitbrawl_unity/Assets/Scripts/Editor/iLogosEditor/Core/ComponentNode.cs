using System;
using System.Collections.Generic;
using UnityEngine;

namespace iLogosEditor.Core
{
    public interface IComponentIMGUI : IDisposable
    {
        void Render();
        void Update(float deltaTime);
    }

    public abstract class ComponentNode<TProps> : IComponentIMGUI where TProps : struct
    {
        private class ComponentMeta
        {
            public Type Type;
            public int Hash;
            public bool Used;
            public IComponentIMGUI Instance;
        }

        protected TProps Props { get; }
        private readonly List<ComponentMeta> _componentsList = new List<ComponentMeta>();
        private int _componentsCaret;

        protected ComponentNode(TProps props)
        {
            Props = props;
        }

        private static ComponentMeta ProduceComponent(Type componentType, int componentHash, params object[] args)
        {
            var instance = Activator.CreateInstance(componentType, args) as IComponentIMGUI;

            return new ComponentMeta
            {
                Type = componentType,
                Instance = instance,
                Hash = componentHash,
                Used = true
            };
        }

        private void HandleComponentRenderRequest(Type componentType, int componentHash, params object[] args)
        {
            ComponentMeta component;

            var foundIndex = _componentsList.FindIndex(_componentsCaret, c => c.Hash == componentHash);

            if (foundIndex == -1)
            {
                // no component with the same hash, so a new component needs to be inserted to the current caret position
                component = ProduceComponent(componentType, componentHash, args);

                _componentsList.Insert(_componentsCaret, component);
                _componentsCaret++;
            }
            else
            {
                component = _componentsList[foundIndex];
                _componentsCaret = foundIndex + 1;
            }

            // render the component
            component.Instance.Render();

            // Mark component as used so it won't be deleted
            component.Used = true;
        }

        private void RenderComponent(Type componentType, object args)
        {
            // calculate hash for args and type
            int hash = componentType.GetHashCode() ^ args.GetHashCode();

            // render component
            HandleComponentRenderRequest(componentType, hash, args);
        }

        protected void RenderComponent(ComponentInfo componentInfo)
        {
            RenderComponent(componentInfo.Type, componentInfo.Input);
        }

        protected void RenderComponent<TComponent>()
            where TComponent : ComponentNode<NoneArgs>
        {
            RenderComponent(typeof(TComponent), NoneArgs.Instance);
        }

        protected void RenderComponent<TComponent, TArgs>(TArgs args)
            where TComponent : ComponentNode<TArgs> where TArgs : struct
        {
            RenderComponent(typeof(TComponent), args);
        }

        void IComponentIMGUI.Render()
        {
            ClearComponentsUsedState();

            OnRender();

            DisposeUnusedComponents();
        }

        private void ClearComponentsUsedState()
        {
            _componentsCaret = 0;
            _componentsList.ForEach(c => c.Used = false);
        }

        private void DisposeUnusedComponents()
        {
            _componentsList.RemoveAll(component =>
            {
                if (component.Used) return false; // don't dispose used components

                component.Instance.Dispose();

                return true;
            });
        }

        void IComponentIMGUI.Update(float deltaTime)
        {
            OnUpdate(deltaTime);

            _componentsList.ForEach(c => c.Instance.Update(deltaTime));
        }


        void IDisposable.Dispose()
        {
            _componentsList.ForEach(c => c.Instance.Dispose());
            _componentsList.Clear();

            OnDispose();
        }

        protected virtual void OnUpdate(float deltaTime)
        {
        }

        protected virtual void OnRender()
        {
        }

        protected virtual void OnDispose()
        {
        }
    }
}