using System;
using Photon.Deterministic;
using Quantum;
using Quantum.Commands.Game;
using UniRx;
using Zenject;

namespace Gameplay.Game.Mediator
{
    public class GameStateQuantumMediator : IInitializable, IDisposable, IGameStateQuantumMediator
    {
        private readonly ReactiveProperty<FP> _endGameTime = new();
        private readonly ReactiveProperty<FP> _prepareRoundTime = new();


        private readonly ReactiveProperty<FP> _roundTime = new();
        private IGameStateCallbackObserver _callbackObserver;

        private readonly ReactiveDictionary<PlayerRef, PlayerGameData> _players = new();
        private readonly ReactiveDictionary<int, PlayerGameData> _bots = new();

        public void Dispose()
        {
            QuantumCallback.UnsubscribeListener(this);
            QuantumEvent.UnsubscribeListener(this);
            _callbackObserver = null;
        }

        public event Action<GameEndReasonType> OnGameEnd;

        public IReadOnlyReactiveDictionary<PlayerRef, PlayerGameData> Players => _players;
        public IReadOnlyReactiveDictionary<int, PlayerGameData> Bots => _bots;
        public IReadOnlyReactiveProperty<FP> PrepareRoundTime => _prepareRoundTime;
        public IReadOnlyReactiveProperty<FP> RoundTime => _roundTime;
        public IReadOnlyReactiveProperty<FP> EndGameTime => _endGameTime;

        public void SetObserver(IGameStateCallbackObserver callbackObserver)
        {
            _callbackObserver = callbackObserver;
        }

        public void Initialize()
        {
            QuantumCallback.Subscribe<CallbackUpdateView>(this, UpdateView);
            QuantumEvent.Subscribe<EventGameEnd>(this, OnGameEnded);
            QuantumEvent.Subscribe<EventGamePrepareTimerExpired>(this, OnGamePrepareTimerExpired);
            QuantumEvent.Subscribe<EventGamePrepareTimerStarted>(this, OnGamePrepareTimerStarted);
            QuantumEvent.Subscribe<EventGameRoundTimerInitialized>(this, OnGameRoundTimerInitialized);
        }

        private void OnGameRoundTimerInitialized(EventGameRoundTimerInitialized callback)
        {
            _callbackObserver.OnGameRoundTimerInitialized(callback.Time);
        }

        private void OnGamePrepareTimerStarted(EventGamePrepareTimerStarted callback)
        {
            _players.Clear();
            _bots.Clear();
            _callbackObserver?.OnGamePrepareTimerStarted();
        }

        private void OnGamePrepareTimerExpired(EventGamePrepareTimerExpired callback)
        {
            _callbackObserver?.OnGamePrepareTimerExpired();
        }

        private void UpdateView(CallbackUpdateView callback)
        {
            var f = callback.Game.Frames.Verified;

            UpdatePrepareGameRound(f);
            UpdateGameRound(f);
            UpdatePlayer(f);
        }

        private void UpdatePrepareGameRound(Frame f)
        {
            if (f.TryGetSingleton<PrepareGameTimer>(out var timer))
            {
                _prepareRoundTime.Value = timer.Value;
            }
        }

        private void UpdateGameRound(Frame f)
        {
            if (f.TryGetSingleton<RoundGameTimer>(out var timer))
            {
                _roundTime.Value = timer.Value;
            }
        }

        private void UpdatePlayer(Frame f)
        {
            var filter = f.Filter<PlayerLink, PlayerInitData, Health, Lives, Transform2D, SelectedCharacter>();

            while (filter.Next(out var entity, out var link, out var initData, out var health, out var live,
                       out var transform, out var selectedCharacter))
            {
                PlayerGameData data;

                if (!_players.ContainsKey(link.Player))
                {
                    data = new PlayerGameData();
                    var playerData = f.FindAsset<PlayerData>(initData.Value.Id);
                    data.MaxHealth.Value = playerData.Health.Health;
                    data.MaxLives.Value = playerData.Health.Lives;

                    var maxSpecialCooldownTime =
                        f.FindAsset<SpecialAttackData>(playerData.Attack.SpecialAttack.Id).CooldownTime;

                    data.MaxSpecialAtkCooldown.Value = maxSpecialCooldownTime;
                    data.CurSpecialAtkCooldown.Value = maxSpecialCooldownTime;

                    data.MaxDashCooldown.Value = playerData.Dash.DashCooldown;
                    data.CurDashCooldown.Value = playerData.Dash.DashCooldown;

                    data.PlayerRef.Value = link.Player;

                    data.SelectedCharacterType.Value = selectedCharacter.Value;
                    data.IsBot.Value = f.TryGet<BotController>(entity, out var controller);

                    data.playerTeam.Value = GameplayUtilities.GetPlayerTeamID(f,entity);

                    _players.Add(link.Player, data);
                }
                else
                {
                    data = _players[link.Player];
                }

                data.CurHealth.Value = health.Current;
                data.CurLives.Value = live.Current;
                data.CurPosition.Value = transform.Position;
                data.CurSpecialAtkCooldown.Value = f.Has<SpecialAtkCooldown>(entity)
                    ? f.Get<SpecialAtkCooldown>(entity).Value
                    : data.MaxSpecialAtkCooldown.Value;

                data.CurDashCooldown.Value = f.Has<DashCooldown>(entity)
                    ? f.Get<DashCooldown>(entity).Value
                    : data.MaxDashCooldown.Value;
            }
        }

        private void OnGameEnded(EventGameEnd callback)
        {
            OnGameEnd?.Invoke(callback.Reason);
        }
    }
}