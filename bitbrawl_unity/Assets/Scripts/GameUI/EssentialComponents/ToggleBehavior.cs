using System;
using GameUI.Base;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameUI.EssentialComponents
{
    public class ToggleBehavior : MonoBehaviour
    {
        [SerializeField]
        private ToggleBase[] _toggles;

        private bool _isActive;

        public bool IsForceActive { get; private set; }

        /*public void OnPointerEnter(PointerEventData eventData)
        {
            _isActive = true;
            SetState(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isActive = false;
            SetState(IsForceActive);
        }*/

        public void SetActive(bool willActive)
        {
            _isActive = willActive;
            SetState((willActive)?true: IsForceActive);
        }

        void SetForceActive(bool forceHover)
        {
            if (IsForceActive == forceHover)
            {
                return;
            }

            IsForceActive = forceHover;

            Array.ForEach(_toggles, t => t.SetState(IsForceActive || _isActive));
            SetState(IsForceActive || _isActive);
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
            SetForceActive(!IsForceActive);
        }
    }
}