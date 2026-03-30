using System;
using Quantum.Core.Patterns;
using Quantum.Systems.MatchFSM.States;

namespace Quantum.Core.StateMachine
{
    public static unsafe class GameStateMachine
    {
        public static void SwitchState(Frame f, MatchState state)
        {
            var prevState = GetState(f.Global->CurState);
            var targetState = GetState(state);

            if (prevState == targetState)
                return;

            if (prevState != default)
                f.SystemDisable(prevState);

            if (targetState != default)
                f.SystemEnable(targetState);

            f.Events.MatchStateChanged(f.Global->CurState, state);

            f.Global->CurState = state;
        }

        private static Type GetState(MatchState state)
        {
            switch (state)
            {
                case MatchState.Room:
                {
                    return typeof(RoomStateSystem);
                }
                case MatchState.Game:
                {
                    return typeof(GameStateSystem);
                }
                case MatchState.EndGame:
                {
                    return typeof(EndGameStateSystem);
                }
            }

            return default;
        }
    }
}