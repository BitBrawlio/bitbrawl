using UnityEngine;

namespace GameUI.Base
{
    public abstract class ToggleBase : MonoBehaviour
    {
        [SerializeField]
        private bool _defaultState = true;

        public bool IsToggled { get; private set; }

        private void Awake()
        {
            IsToggled = _defaultState;
            ImmediatelyVisualSetState(_defaultState);
        }

        protected virtual void OnValidate()
        {
            if (Application.isPlaying)
            {
                return;
            }

            TryFetchEditorDependencies();

            if (ValidateDependencies())
            {
                ImmediatelyVisualSetState(_defaultState);
            }
            else
            {
                TryFetchEditorDependencies();
            }
        }

        public void SetState(bool isToggled)
        {
            if (!Application.isPlaying)
            {
                _defaultState = isToggled;
                if (ValidateDependencies())
                {
                    ImmediatelyVisualSetState(isToggled);
                }

                return;
            }

            if (IsToggled == isToggled)
            {
                return;
            }

            IsToggled = isToggled;

            VisualSetState(IsToggled);
        }

        protected abstract void VisualSetState(bool isToggled);
        protected abstract void ImmediatelyVisualSetState(bool isToggled);
        protected abstract void TryFetchEditorDependencies();
        protected abstract bool ValidateDependencies();
    }
}