using System;
using Photon.Deterministic;

namespace Quantum
{
    [Serializable]
    public unsafe partial class TriggerEventName : AIAction
    {
        public AIParamString EventName;
        
        public override void Update(Frame f, EntityRef entity, ref AIContext aiContext)
        {
            base.Update(f, entity, ref aiContext);
            
            if (!HasRequiredComponents(f, entity))
                return;
            
            AIBlackboardComponent* bb = f.Unsafe.GetPointer<AIBlackboardComponent>(entity);
            AIConfig config = f.FindAsset<AIConfig>(f.Get<HFSMAgent>(entity).Config.Id);

            string eventName = EventName.Resolve(f, entity, bb, config);
            
            HFSMManager.TriggerEvent(f, entity, eventName);
        }
    }
}