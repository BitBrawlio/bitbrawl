namespace Quantum
{
    public unsafe class CustomAnimatorStateSystem : SystemSignalsOnly, ISignalOnAnimatorStateEnter,
        ISignalOnAnimatorStateUpdate, ISignalOnAnimatorStateExit
    {
        public void OnAnimatorStateEnter(Frame f, EntityRef entity, CustomAnimator* animator)
        {
            var state = CustomAnimator.GetCurrentState(f, animator);

            if (state != null)
            {
                var stateAsset = f.FindAsset<PlayerAnimatorState>(state.StateAsset.Id);
                if (stateAsset != null)
                {
                    for (var i = 0; i < stateAsset.Behaviours.Count; i++)
                        f.FindAsset<CustomAnimatorBehaviour>(stateAsset.Behaviours[i].Id).OnEnter(f, entity, animator);
                }
            }
        }

        public void OnAnimatorStateExit(Frame f, EntityRef entity, CustomAnimator* animator)
        {
            var state = CustomAnimator.GetCurrentState(f, animator);

            if (state != null)
            {
                var stateAsset = f.FindAsset<PlayerAnimatorState>(state.StateAsset.Id);

                if (stateAsset != null)
                {
                    for (var i = 0; i < stateAsset.Behaviours.Count; i++)
                        f.FindAsset<CustomAnimatorBehaviour>(stateAsset.Behaviours[i].Id).OnExit(f, entity, animator);
                }
            }
        }

        public void OnAnimatorStateUpdate(Frame f, EntityRef entity, CustomAnimator* animator)
        {
            var state = CustomAnimator.GetCurrentState(f, animator);
            if(state.name == "running")
            {
                f.Events.OnPlayerselfRunStart(entity);
            }
            else
            {
                f.Events.OnPlayerselfRunEnd(entity);
            }

            if (state != null)
            {
                var stateAsset = f.FindAsset<PlayerAnimatorState>(state.StateAsset.Id);

                if (stateAsset?.Behaviours == null)
                {
                    return;
                }

                for (var i = 0; i < stateAsset.Behaviours.Count; i++)
                    if (f.FindAsset<CustomAnimatorBehaviour>(stateAsset.Behaviours[i].Id).OnUpdate(f, entity, animator))
                    {
                        break;
                    }
            }
        }
    }
}