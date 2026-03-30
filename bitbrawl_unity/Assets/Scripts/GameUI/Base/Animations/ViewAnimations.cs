using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace GameUI.Base.Animations
{
    public class ViewAnimations : MonoBehaviour
    {
        [SerializeField]
        private AnimationBehaviourBase[] _inAnimations;

        [SerializeField]
        private AnimationBehaviourBase[] _outAnimations;

        public async UniTask PlayIn()
        {
            if (_inAnimations == null)
            {
                return;
            }

            await Play(_inAnimations);
        }

        public async UniTask PlayOut()
        {
            if (_outAnimations == null)
            {
                return;
            }

            await Play(_outAnimations);
        }

        private async UniTask Play(AnimationBehaviourBase[] animations)
        {
            var waitTime = 0f;
            foreach (var animation in animations)
            {
                animation.Play();
                waitTime = Mathf.Max(waitTime, animation.Duration);
            }

            await UniTask.Delay(TimeSpan.FromSeconds(waitTime), DelayType.DeltaTime, PlayerLoopTiming.Update,
                gameObject.GetCancellationTokenOnDestroy());
        }
    }
}