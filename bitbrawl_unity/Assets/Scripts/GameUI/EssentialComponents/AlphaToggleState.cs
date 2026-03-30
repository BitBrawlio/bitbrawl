using System;
using DG.Tweening; // Test 4
using GameUI.Base;
using UnityEngine;

namespace GameUI.EssentialComponents
{
    public class AlphaToggleState : ToggleBase
    {
        [SerializeField]
        private CanvasGroup _canvasGroup;

        [SerializeField]
        private StateInfo _disabledState;

        [SerializeField]
        private StateInfo _enabledState;

        private Sequence _sequence;

        private void OnDestroy()
        {
            _sequence?.Kill();
        }

        protected override void VisualSetState(bool isToggled)
        {
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            
            _sequence.Append(isToggled
                    ? DoAnimation(_enabledState.Alpha, _enabledState.AnimationInfo)
                    : DoAnimation(_disabledState.Alpha, _disabledState.AnimationInfo))
                .SetLink(_canvasGroup.gameObject);
        }

        protected override void ImmediatelyVisualSetState(bool isToggled)
        {
            _canvasGroup.alpha = isToggled ? _enabledState.Alpha : _disabledState.Alpha;
        }

        private Tween DoAnimation(float to, AnimationInfo animationInfo)
        {
            return _canvasGroup
                .DOFade(to, animationInfo.Duration)
                .SetDelay(animationInfo.Delay)
                .SetEase(animationInfo.Ease)
                .SetLink(_canvasGroup.gameObject);
        }

        protected override bool ValidateDependencies()
        {
            return _canvasGroup;
        }

        protected override void TryFetchEditorDependencies()
        {
            if (_canvasGroup == null)
            {
                _canvasGroup = GetComponent<CanvasGroup>();
            }
        }

        [Serializable]
        private class AnimationInfo
        {
            public float Duration = 0.5f;
            public Ease Ease = Ease.Linear;
            public float Delay;
        }

        [Serializable]
        private class StateInfo
        {
            public float Alpha;
            public AnimationInfo AnimationInfo;
        }
    }
}