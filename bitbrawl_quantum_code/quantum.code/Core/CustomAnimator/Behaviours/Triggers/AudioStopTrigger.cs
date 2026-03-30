using System;

namespace Quantum
{
    [Serializable]
    public class AudioStopTrigger : SFXAnimatorTriggerBehaviour
    {
        protected override unsafe bool OnTriggerBehaviour(Frame f, EntityRef entity, CustomAnimator* animator,
            Transform2D* transform)
        {
            f.Events.OnStopSoundClip(Asset);
            return true;
        }
    }
}