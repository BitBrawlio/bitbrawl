using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening; // Test 8
using GameUI.Base;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GameUI.EssentialComponents
{
    [DisallowMultipleComponent]
    public class BlinkToggleState : ToggleBase
    {
        private Tween _tween;

        [SerializeField]
        private CanvasGroup _canvasGroup;

        [SerializeField]
        private AnimationStateInfo _animState;

        private List<Tween> _tweens = new();

        private Tween DoAnimation(AnimationStateInfo state)
        {
            var startPosition = 0f;
            
            if (state.IsSynced)
            {
                DOTween.TweensById(state.TweenID, true, _tweens);
            
                var activeTween = _tweens.FirstOrDefault();
            
                if (activeTween != null)
                    startPosition = activeTween.fullPosition;
            }
            
            var tween = _canvasGroup.DOFade(0, state.AnimDuration)
                .SetLoops(state.Loops, state.LoopType)
                .SetEase(state.EasingFunction)
                .SetId(state.TweenID == -1 ? GetInstanceID() : state.TweenID);
            
            tween.fullPosition = startPosition;
            
            return tween;

            // return null;
        }

        private void OnDestroy()
        {
            _tween?.Kill();
        }

        protected override void VisualSetState(bool isToggled)
        {
            _tween?.Kill();

            _canvasGroup.alpha = 1;

            if (isToggled)
            {
                _tween = DoAnimation(_animState);
            }
        }

        protected override void ImmediatelyVisualSetState(bool isToggled)
        {
        }

        protected override void TryFetchEditorDependencies()
        {
            TryGetComponent(out _canvasGroup);
        }

        protected override bool ValidateDependencies()
        {
            return _canvasGroup;
        }

        [Serializable]
        private class AnimationStateInfo
        {
            public float AnimDuration;

            public Ease EasingFunction;

            public int Loops;

            [ShowIf("@this.Loops > 0 || this.Loops == -1")]
            public LoopType LoopType;

            [OnValueChanged("ResetTweenID")]
            public bool IsSynced;

            [ShowIf("IsSynced")]
            [InfoBox("Avoid duplicate ID`s", InfoMessageType.Warning)]
            public int TweenID;

            private void ResetTweenID()
            {
                if (!IsSynced)
                    TweenID = -1;
            }
        }
    }
}