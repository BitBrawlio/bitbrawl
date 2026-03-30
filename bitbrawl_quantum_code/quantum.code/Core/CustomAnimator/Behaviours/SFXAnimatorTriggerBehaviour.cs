using Quantum.Systems.Logger;

namespace Quantum
{
    public abstract unsafe class SFXAnimatorTriggerBehaviour : PlayerAnimatorBehaviour
    {
        public AssetRefSoundClip Asset;

        public override void OnEnter(Frame f, EntityRef fighterRef, CustomAnimator* animator, Transform2D* transform)
        {
        }
        
        public override bool OnUpdate(Frame frame, EntityRef entity, CustomAnimator* animator, Transform2D* transform)
        {
            var triggeredList = frame.ResolveList(animator->TriggeredStateBehaviours);

            if (triggeredList.IndexOf(Guid) >= 0)
            {
                return false;
            }

            var asset = frame.FindAsset<SoundClip>(Asset.Id);

            if (asset == null || Asset == null)
            {
                frame.LogWarning($"Cant find asset for anim {CustomAnimator.GetCurrentState(frame, animator).name}");

                return true;
            }

            if (animator->time < asset.Delay)
                return false;
            
            triggeredList.Add(Guid);
            return OnTriggerBehaviour(frame, entity, animator, transform);
        }

        protected abstract bool OnTriggerBehaviour(Frame frame, EntityRef entity, CustomAnimator* animator, Transform2D* transform);

        public override void OnExit(Frame frame, EntityRef fighterRef, CustomAnimator* animator, Transform2D* transform)
        {
            var triggeredList = frame.ResolveList(animator->TriggeredStateBehaviours);
            triggeredList.Remove(Guid);
        }
    }
}