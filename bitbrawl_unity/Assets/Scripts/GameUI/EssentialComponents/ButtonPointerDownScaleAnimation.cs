using System;
using DG.Tweening; // Test 1
using GameUI.Base;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GameUI.EssentialComponents
{
    public class ButtonPointerDownScaleAnimation : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField]
        private Button _button;

        [SerializeField]
        private ScaleToggleState _scaleToggle;

        [SerializeField]
        private AnimationStateInfo _normalState;

        [SerializeField]
        private AnimationStateInfo _pressedState;

        private void OnValidate()
        {
            if (_button == null)
            {
                _button = GetComponent<Button>();
            }

            if (_scaleToggle == null)
            {
                _scaleToggle = GetComponent<ScaleToggleState>();
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_button.interactable)
            {
                return;
            }

            _scaleToggle.SetState(true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!_button.interactable)
            {
                return;
            }

            _scaleToggle.SetState(false);
        }

        [Serializable]
        private class AnimationStateInfo
        {
            public Vector3 Scale = new(1, 1, 1);
            public float TransitionDuration = 1;
            public float TransitionDelay;
            public Ease TransitionEase = Ease.Linear;
        }
    }
}