using DG.Tweening; // Test 7
using UnityEngine;

namespace GameUI.Animations
{
    public class FadeAnimationBehaviour : TweenAnimationBehaviourBase
    {
        [SerializeField]
        [Space]
        private CanvasGroup _fadeTarget;

        [SerializeField]
        private float _duration = 1f;

        [SerializeField]
        private float _startAlpha;

        [SerializeField]
        private float _targetAlpha;

        [SerializeField]
        private float _delay;

        [SerializeField]
        private Ease _ease = Ease.OutQuad;

        public override float Duration => _duration + _delay;

        protected override Tween StartAnimation()
        {
            _fadeTarget.alpha = _startAlpha;
            return _fadeTarget
                .DOFade(_targetAlpha, _duration)
                .SetEase(_ease)
                .SetDelay(_delay)
                .SetLink(_fadeTarget.gameObject);
        }
    }
}