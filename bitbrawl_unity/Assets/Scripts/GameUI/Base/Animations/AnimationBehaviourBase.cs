using UnityEngine;

namespace GameUI.Base.Animations
{
    public abstract class AnimationBehaviourBase : MonoBehaviour, IAnimation
    {
        public abstract float Duration { get; }
        public abstract bool IsPlaying { get; }

        public abstract void Play();
        public abstract void Stop();
    }
}