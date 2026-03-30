namespace Quantum
{
    public static unsafe class HFSMHelper
    {
        public static void SetupHFSM(Frame f, EntityRef entity, AssetRefHFSMRoot hfsm)
        {
            // Get global information to assign HFSM and more
            var runtimeConfig = f.RuntimeConfig;
            
            // Setup the blackboard
            f.Add<AIBlackboardComponent>(entity, out var blackboardComponent);
            var blackboardInitializer = f.FindAsset<AIBlackboardInitializer>(runtimeConfig.BlackboardInitializer.Id);
            AIBlackboardInitializer.InitializeBlackboard(f, blackboardComponent, blackboardInitializer);
            
            // Setup the agent
            f.Add<HFSMAgent>(entity, out var hfsmAgent);
            HFSMRoot hfsmRoot = f.FindAsset<HFSMRoot>(hfsm.Id);
            HFSMManager.Init(f, entity, hfsmRoot);
            hfsmAgent->Config = runtimeConfig.AIConfig;
        }
    }
}
