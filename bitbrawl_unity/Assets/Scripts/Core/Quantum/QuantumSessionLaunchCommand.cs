using System;
using System.Threading.Tasks;
using Core.Manager.Interfaces;
using Core.Network.Interface;
using Cysharp.Threading.Tasks;
using Quantum;
using Zenject;
using Photon.Deterministic;
using Random = UnityEngine.Random;

namespace Core.Quantum
{
    public class QuantumSessionLaunchCommand : IInitializable, IDisposable
    {
        private readonly RuntimeConfig _config;
        private readonly IMatchmaker _matchmaker;
        private readonly ISceneManager _sceneManager;
        private TaskCompletionSource<bool> _tcs;

        public QuantumSessionLaunchCommand(RuntimeConfig config, IMatchmaker matchmaker, ISceneManager sceneManager)
        {
            _config = config;
            _matchmaker = matchmaker;
            _sceneManager = sceneManager;
        }

        public void Initialize()
        {
            QuantumCallback.Subscribe<CallbackGameStarted>(this, OnGameStarted);
        }

        public void Dispose()
        {
            QuantumCallback.UnsubscribeListener(this);
        }

        private void OnGameStarted(CallbackGameStarted callback)
        {
            _tcs?.TrySetResult(true);
        }

        public async UniTask Execute()
        {
            await _sceneManager.LoadScene(ActiveScenes.Game);

            _config.Seed = Random.Range(0, 10);

            _config.GameMode = _matchmaker.GameMode.Value;
            var GameModeData = UnityDB.FindAsset<GameModeContainerAsset>(_config.GameModeContainer.Id).Settings.GameMode;
            int maxPlayer = GameModeData[_config.GameMode].teamCount * GameModeData[_config.GameMode].teamMemberCount;
            _config.MaxPlayerCharacters = maxPlayer;

            if (_matchmaker.IsBotMatch.Value)
            {
                _config.IsBotMatch = _matchmaker.IsBotMatch.Value;
                _matchmaker.IsBotMatch.Value = false;
            }
            _config.IsTournamentMatch = _matchmaker.IsTournamentMatch.Value;
            if (_matchmaker.IsTournamentMatch.Value)
            {
                var minGameLength = TournamentMatchHandler.instance.GetMinGameLength() * 60;
                _config.RoundGameTimer = FPMath.Min((minGameLength < 0)? _config.RoundGameTimerDefault : FP.FromFloat_UNSAFE(minGameLength), FP.FromFloat_UNSAFE(TournamentMatchHandler.instance.GetTimeUntilDeadline()));
            }
            else
            {
                _config.RoundGameTimer = _config.RoundGameTimerDefault;
            }

            int newLocalPlayerCount = 1;

            if (TournamentMatchHandler.instance.IsSpectator())
                newLocalPlayerCount = 0;

            var param = new QuantumRunner.StartParameters
            {
                RuntimeConfig = _config,
                DeterministicConfig = DeterministicSessionConfigAsset.Instance.Config,
                ReplayProvider = null,
                GameMode = Photon.Deterministic.DeterministicGameMode.Multiplayer,
                InitialFrame = 0,
                PlayerCount = _config.MaxPlayerCharacters,
                LocalPlayerCount = newLocalPlayerCount,
                RecordingFlags = RecordingFlags.None,
                NetworkClient = _matchmaker.Client.Value,
                StartGameTimeoutInSeconds = 4f,
            };

            QuantumRunner.StartGame(_matchmaker.Client.Value.LocalPlayer.UserId, param);

            GlobalMatchmaker.Instance.matchmaker = _matchmaker;

            _tcs = new TaskCompletionSource<bool>();

            await _tcs.Task;

            _tcs = null;
        }
    }
}