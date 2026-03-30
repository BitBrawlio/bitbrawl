using GameUI.EssentialComponents;
using UnityEngine;

namespace GameUI.Base
{
    [RequireComponent(typeof(AlphaToggleState))]
    public class VisibleToggleState : ToggleBase
    {
        [SerializeField]
        private bool _controlInteractable = true;

        [SerializeField]
        private CanvasGroup _canvasGroup;

        [SerializeField]
        private AlphaToggleState _alphaToggle;

        protected override void VisualSetState(bool isToggled)
        {
            InternalSetState(isToggled);
        }

        protected override void ImmediatelyVisualSetState(bool isToggled)
        {
            InternalSetState(isToggled);
        }

        protected override void TryFetchEditorDependencies()
        {
            if (_canvasGroup == null)
            {
                _canvasGroup = GetComponent<CanvasGroup>();
            }

            if (_alphaToggle == null)
            {
                _alphaToggle = GetComponent<AlphaToggleState>();
            }
        }

        protected override bool ValidateDependencies()
        {
            return _canvasGroup && _alphaToggle;
        }

        private void InternalSetState(bool isToggled)
        {
            _alphaToggle.SetState(isToggled);

            if (!_controlInteractable)
            {
                return;
            }

            _canvasGroup.interactable = isToggled;
            _canvasGroup.blocksRaycasts = isToggled;
        }
    }
}