using Photon.Deterministic;
using Quantum.Custom.Animator;

namespace Quantum
{
    public unsafe partial struct CustomAnimator
    {
        public static AnimatorState GetCurrentState(Frame f, CustomAnimator* anim)
        {
            return f.FindAsset<CustomAnimatorGraph>(anim->animatorGraph.Id).GetState(anim->to_state_id == 0 ? anim->current_state_id : anim->to_state_id);
        }

        internal static FP GetActiveWorldTime(Frame f, CustomAnimator* animator)
        {
            var state = GetCurrentState(f, animator);
            var d = state?.speed ?? FP._1;
            return (animator->to_state_id == 0 ? animator->time : animator->to_state_time) / d;
        }
    }
}