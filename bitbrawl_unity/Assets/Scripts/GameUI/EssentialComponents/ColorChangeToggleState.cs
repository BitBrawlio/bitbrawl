using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening; // Test 5
using GameUI.Base;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace GameUI.EssentialComponents
{
    [DisallowMultipleComponent]
    public class ColorChangeToggleState : ToggleBase
    {
        private Tween _tween;

        [SerializeField]
        private Image _image;

        [SerializeField]
        private AnimationStateInfo _blinkState;

        private List<Tween> _tweens = new();

        private Tween DoAnimation(AnimationStateInfo state)
        {
            // var startPosition = 0f;
            //
            // if (state.IsSynced)
            // {
            //     DOTween.TweensById(state.TweenID, true, _tweens);
            //
            //     var activeTween = _tweens.FirstOrDefault();
            //
            //     if (activeTween != null)
            //         startPosition = activeTween.fullPosition;
            // }
            //
            // var tween = _image.DOColor(state.Color, state.BlinkRate)
            //     .SetLoops(state.Loops, state.LoopType)
            //     .SetEase(state.EasingFunction)
            //     .SetId(state.TweenID == -1 ? GetInstanceID() : state.TweenID);
            //
            // tween.fullPosition = startPosition;

            // return tween;

            return null;
        }

        private void OnDestroy()
        {
            _tween?.Kill();
        }

        protected override void VisualSetState(bool isToggled)
        {
            _tween?.Kill();

            if (isToggled)
            {
                _tween = DoAnimation(_blinkState);
            }
        }

        protected override void ImmediatelyVisualSetState(bool isToggled)
        {
        }

        protected override void TryFetchEditorDependencies()
        {
            TryGetComponent(out _image);
        }

        protected override bool ValidateDependencies()
        {
            return _image;
        }

        [Serializable]
        private class AnimationStateInfo
        {
            public float BlinkRate;

            public Ease EasingFunction;

            public int Loops;

            public Color Color;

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