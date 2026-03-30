using Quantum.Core.StateMachine;
using Quantum.Core.StateMachine.States;
using System.Linq;

namespace Quantum.Systems.MatchFSM.States
{
    public unsafe class GameStateSystem : BaseStateSystem
        , ISignalOnGamePrepareTimerExpired
        , ISignalOnGameRoundTimerExpired
        , ISignalOnGameEndTimerExpired
        , ISignalOnPlayerDead
        , ISignalOnPlayerDisconnected
    {
        public override void OnEnabled(Frame f)
        {
            var prepareRoundEntity = f.Create();
            f.Add(prepareRoundEntity, new PrepareGameTimer { Value = f.RuntimeConfig.PrepareGameTimer });
            f.Events.GamePrepareTimerStarted();
            f.Events.GameRoundTimerInitialized(f.RuntimeConfig.RoundGameTimer);

            var container = f.Create();
            f.Add(container, new DescentCollisionContainer());

            var levelsContainer = f.FindAsset<LevelsContainer>(f.RuntimeConfig.Levels.Id);
            var curLevel = levelsContainer.Levels[f.Global->LevelIndex];
            f.Signals.PerformSoundClip(curLevel.Sfx.Ambience, true);
            f.Signals.PerformSoundClip(curLevel.Sfx.Music, true);
        }

        public void OnGamePrepareTimerExpired(Frame f)
        {
            foreach (var pair in f.Unsafe.GetComponentBlockIterator<InputBlocked>())
                f.Remove<InputBlocked>(pair.Entity);

            var roundEntity = f.Create();
            f.Add(roundEntity, new RoundGameTimer { Value = f.RuntimeConfig.RoundGameTimer });
            f.Events.GamePrepareTimerExpired();
        }

        public void OnGameRoundTimerExpired(Frame f)
        {
            var scoreResult = GameplayUtilities.GetGameScore(f);

            for (int i = 0; i < scoreResult->TeamsScore.Length; i++)
            {
                if (!scoreResult->TeamsScore[i].TeamEntity.IsValid)
                    continue;

                var TeamComponentList = f.ResolveList(f.Get<TeamInfo>(scoreResult->TeamsScore[i].TeamEntity).TeamMember);
                foreach (var teamMemberEntity in TeamComponentList)
                {
                    f.Add<InputBlocked>(teamMemberEntity);
                    f.Signals.OnPlayerFinishState(teamMemberEntity, scoreResult->TeamsScore[i].IsWinner);
                }
            }

            GameEnd(f, GameEndReasonType.Timer);
        }

        public void OnPlayerDisconnected(Frame f, PlayerRef player)
        {
            var filter = f.Filter<PlayerLink>();

            while (filter.NextUnsafe(out var entity, out var link))
            {
                if (link ->Player == player)
                {
                    foreach (var info in f.Unsafe.GetComponentBlockIterator<TeamInfo>())
                    {
                        var TeamComponentList = f.ResolveList(info.Component->TeamMember);

                        if (TeamComponentList.Contains(entity))
                        {
                            info.Component->DisconnectedCount++;

                            if (info.Component->DieCount + info.Component->DisconnectedCount >= TeamComponentList.Count)
                            {
                                while (filter.NextUnsafe(out var otherEntity, out var otherLink))
                                {
                                    if (otherLink->Player != player)
                                    {
                                        f.Add<InputBlocked>(otherEntity);
                                        f.Signals.OnPlayerFinishState(entity, true);
                                    }
                                }

                                GameEnd(f, GameEndReasonType.Disconnect);
                            }
                        }

                    }
                    break;
                }
            }
        }

        public void OnPlayerDead(Frame f, EntityRef targetEntity)
        {
            var filter = f.Filter<PlayerLink>();
            
            if (!f.TryGetSingletonEntityRef<RoundGameTimer>(out var e))
            {
                return;
            }
            
            while (filter.NextUnsafe(out var entity, out var link))
            {
                if (entity != targetEntity)
                {
                    f.Add<InputBlocked>(entity);
                    f.Signals.OnPlayerFinishState(entity, true);
                }
                else
                {
                    f.Events.OnPlayerDead(entity);
                }
            }

            GameEnd(f, GameEndReasonType.Death);
        }

        private void GameEnd(Frame f, GameEndReasonType reason)
        {
            if (f.TryGetSingletonEntityRef<RoundGameTimer>(out var roundGameTimeEntity))
                f.Destroy(roundGameTimeEntity);

            if (f.TryGetSingleton<EndGameTimer>(out var singleton))
                return;

            var endGameEntity = f.Create();
            f.Add(endGameEntity, new EndGameTimer { Value = f.RuntimeConfig.EndGameTimer });
            f.Events.GameEnd(reason);
        }

        public void OnGameEndTimerExpired(Frame f)
        {
            GameStateMachine.SwitchState(f, MatchState.EndGame);
        }

        public override void OnDisabled(Frame f)
        {
            if (f.TryGetSingletonEntityRef<DescentCollisionContainer>(out var descentEntity))
                f.Destroy(descentEntity);

            var levelsContainer = f.FindAsset<LevelsContainer>(f.RuntimeConfig.Levels.Id);
            var curLevel = levelsContainer.Levels[f.Global->LevelIndex];
            f.Events.OnStopSoundClip(curLevel.Sfx.Ambience);
            f.Events.OnStopSoundClip(curLevel.Sfx.Music);
        }
    }
}