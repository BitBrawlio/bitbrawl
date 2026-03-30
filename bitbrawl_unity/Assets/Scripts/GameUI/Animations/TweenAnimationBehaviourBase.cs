using DG.Tweening; // Test 2
using GameUI.Base.Animations;

namespace GameUI.Animations
{
    public abstract class TweenAnimationBehaviourBase : AnimationBehaviourBase
    {
        private Tween _tween;
        public override bool IsPlaying => _tween != null && _tween.IsPlaying();

        private void OnDestroy()
        {
            _tween?.Kill();
        }

        public override void Play()
        {
            _tween?.Kill();
            _tween = StartAnimation();
        }

        public override void Stop()
        {
            _tween?.Kill();
        }

        protected abstract Tween StartAnimation();
    }
}