using System;
using GameUI.Base;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameUI.EssentialComponents
{
    public class ButtonHoverToggleBehaviour : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField]
        private ToggleBase[] _toggles;

        private bool _pointerIsOver;

        public bool IsForceHovered { get; private set; }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _pointerIsOver = true;
            SetState(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _pointerIsOver = false;
            SetState(IsForceHovered);
        }

        public void SetForceHover(bool forceHover)
        {
            if (IsForceHovered == forceHover)
            {
                return;
            }

            IsForceHovered = forceHover;

            Array.ForEach(_toggles, t => t.SetState(IsForceHovered || _pointerIsOver));
            SetState(IsForceHovered || _pointerIsOver);
        }

        private void SetState(bool state)
        {
            if (_toggles.Length > 0)
            {
                Array.ForEach(_toggles, t => t.SetState(state));
            }
        }

        [ContextMenu(nameof(ToggleSelection))]
        private void ToggleSelection()
        {
            SetForceHover(!IsForceHovered);
        }
    }
}