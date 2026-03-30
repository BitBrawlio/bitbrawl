using Photon.Deterministic;

namespace Quantum
{
    unsafe partial class Frame
    {
        public Custom.Animator.AnimatorUpdater CustomAnimatorUpdater;

        partial void InitUser()
        {
            CustomAnimatorUpdater = new Custom.Animator.AnimatorUpdater();
        }

        public FP ElapsedTime => DeltaTime * (Number - SessionConfig.RollbackWindow);
    }
}