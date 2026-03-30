namespace Quantum
{
    public unsafe class CustomAnimatorSystem : SystemMainThread, ISignalOnComponentAdded<CustomAnimator>
    {
        public void OnAdded(Frame f, EntityRef entity, CustomAnimator* component)
        {
            if (component->animatorGraph.Id != default)
            {
                var animatorGraphAsset = f.FindAsset<CustomAnimatorGraph>(component->animatorGraph.Id);
                CustomAnimator.SetCustomAnimatorGraph(f, component, animatorGraphAsset);
            }
        }

        public override void Update(Frame f)
        {
            f.CustomAnimatorUpdater.Update(f);
        }
    }
}