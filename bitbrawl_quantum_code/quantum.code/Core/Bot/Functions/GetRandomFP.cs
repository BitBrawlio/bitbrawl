using Photon.Deterministic;

namespace Quantum
{
    [System.Serializable]
    public unsafe class GetRandomFP : AIFunction<FP>
    {
        public AIParamFP Min;
        public AIParamFP Max;

        public bool IsInclusive;

        public override FP Execute(Frame f, EntityRef entity, ref AIContext aiContext)
        {
            var blackboard = f.Unsafe.GetPointer<AIBlackboardComponent>(entity);
            AIConfig config = f.FindAsset<AIConfig>(f.Get<HFSMAgent>(entity).Config.Id);

            FP min = Min.Resolve(f, entity, blackboard, config);
            FP max = Max.Resolve(f, entity, blackboard, config);

            if (IsInclusive == true)
            {
                return f.RNG->NextInclusive(min, max);
            }
            else
            {
                return f.RNG->Next(min, max);
            }
        }
    }
}