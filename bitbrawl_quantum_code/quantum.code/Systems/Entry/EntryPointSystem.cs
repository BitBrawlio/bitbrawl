using Quantum.Core.StateMachine;
using Quantum.Systems.Logger;

namespace Quantum.Systems
{
    public unsafe class EntryPointSystem : SystemSignalsOnly
    {
        public override void OnInit(Frame f)
        {
            if (f.Global->CurState != MatchState.Default)
                return;

            f.Log("entry point");
            GameStateMachine.SwitchState(f, MatchState.Room);
        }
    }
}