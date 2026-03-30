using System;
using DG.Tweening; // Test 3
using UnityEngine;

namespace GameUI.Base
{
    public class ScaleToggleState : ToggleBase
    {
        [SerializeField]
        private Transform _scaleTarget;

        [SerializeField]
        private AnimationStateInfo _disabledState;

        [SerializeField]
        private AnimationStateInfo _enabledState;

        private Tween _tween;

        private void OnDestroy()
        {
            _tween?.Kill();
        }

        protected override void VisualSetState(bool isToggled)
        {
            _tween?.Kill();
            _tween = DoAnimation(isToggled ? _enabledState : _disabledState);
        }

        protected override void ImmediatelyVisualSetState(bool isToggled)
        {
            _scaleTarget.localScale = isToggled ? _enabledState.Scale : _disabledState.Scale;
        }

        protected override void TryFetchEditorDependencies()
        {
            if (_scaleTarget == null)
            {
                _scaleTarget = transform;
            }
        }

        protected override bool ValidateDependencies()
        {
            return _scaleTarget;
        }

        private Tween DoAnimation(AnimationStateInfo state)
        {
            return _scaleTarget
                .DOScale(state.Scale, state.TransitionDuration)
                .SetDelay(state.TransitionDelay)
                .SetEase(state.TransitionEase);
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