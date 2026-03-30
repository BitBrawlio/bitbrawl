namespace Quantum
{
	[System.Serializable]
	public unsafe class CheckBoolean : HFSMDecision
	{
		public AIParamBool Boolean;

		public override bool Decide(Frame f, EntityRef entity, ref AIContext aiContext)
		{
			AIBlackboardComponent* blackboard = f.Unsafe.GetPointer<AIBlackboardComponent>(entity);
			AIConfig aiConfig = f.FindAsset<AIConfig>(f.Unsafe.GetPointer<HFSMAgent>(entity)->Config.Id);
			return Boolean.Resolve(f, entity, blackboard, aiConfig);
		}
	}
}
