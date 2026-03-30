using Core.Network.Interface;
using Gameplay.EndGame.Mediator;
using Gameplay.Game.Mediator;
using GameUI.Base;
using GameUI.Routers;
using GameUI.ViewModels.Components;
using GameUI.ViewModels.Popups;
using GameUI.Views.Popups;
using Photon.Deterministic;
using Quantum;
using UniRx;
using UnityEngine;
using Zenject;

namespace GameUI.ViewModels.Screens
{
    public class GameScreenViewModel : ScreenViewModel, IGameStateCallbackObserver
    {
        private readonly ReactiveProperty<float> _gameDurationTimer;

        private readonly ReactiveProperty<bool> _gamePrepareTimerExpired;
        private readonly ReactiveProperty<bool> _gamePrepareTimerStarted;

        public IReadOnlyReactiveCollection<GamePlayerViewModel> Players { get; }
        public IReadOnlyReactiveProperty<float> GameStartTimer { get; }
        public IReadOnlyReactiveProperty<float> GameDurationTimer { get; }
        public ReactiveProperty<bool> GamePrepareTimerExpired { get; }
        public IReadOnlyReactiveProperty<bool> GamePrepareTimerStarted { get; }
        public ReactiveCommand MenuCommand { get; }

        public IMatchmaker Matchmaker;

        public GameScreenViewModel(IMatchmaker matchmaker, GameScreenRouter router,
            PlaceholderFactory<PlayerGameData,
                    GamePlayerViewModel>
                gamePlayerFactory,
            IGameStateQuantumMediator gameStateMediator,
            IEndGameQuantumMediator endGameQuantumMediator,
            PopupsFactory popupsFactory,
            MenuPopupViewModel menuPopupViewModel)
        {
            Matchmaker = matchmaker;
            var players = new ReactiveCollection<GamePlayerViewModel>().AddTo(Disposables);

            var gameStartTimer = new ReactiveProperty<float>().AddTo(Disposables);

            _gameDurationTimer =
                new ReactiveProperty<float>()
                    .AddTo(Disposables);

            gameStateMediator.PrepareRoundTime.Subscribe(UpdateStartTimer).AddTo(Disposables);
            gameStateMediator.RoundTime.Subscribe(UpdateGameTimer).AddTo(Disposables);
            gameStateMediator.Players.ObserveAdd().Subscribe(PlayerAdded).AddTo(Disposables);
            gameStateMediator.Bots.ObserveAdd().Subscribe(BotsAdded).AddTo(Disposables);

            gameStateMediator.SetObserver(this);
            
            _gamePrepareTimerExpired = new ReactiveProperty<bool>().AddTo(Disposables);
            _gamePrepareTimerStarted = new ReactiveProperty<bool>().AddTo(Disposables);

            endGameQuantumMediator.GameEndCommand.Subscribe(reason => router.OpenEndScreen()).AddTo(Disposables);

            GameStartTimer = gameStartTimer.AddTo(Disposables);
            GameDurationTimer = _gameDurationTimer.AddTo(Disposables);
            GamePrepareTimerExpired = _gamePrepareTimerExpired;
            GamePrepareTimerStarted = _gamePrepareTimerStarted;
            Players = players;

            MenuCommand = new ReactiveCommand().AddTo(Disposables);
            MenuCommand.Subscribe(_ =>
                    popupsFactory.OpenPopup<MenuPopupView, MenuPopupViewModel>(menuPopupViewModel).AddTo(Disposables))
                .AddTo(Disposables);

            void UpdateStartTimer(FP value)
            {
                gameStartTimer.Value = value.AsFloat;
            }

            void UpdateGameTimer(FP value)
            {
                _gameDurationTimer.Value = Mathf.Clamp(value.AsFloat, 0, float.MaxValue);
            }

            void PlayerAdded(DictionaryAddEvent<PlayerRef, PlayerGameData> obj)
            {
                players.Add(gamePlayerFactory.Create(obj.Value)
                    .AddTo(Disposables));
            }

            void BotsAdded(DictionaryAddEvent<int, PlayerGameData> obj)
            {
                players.Add(gamePlayerFactory.Create(obj.Value)
                    .AddTo(Disposables));
            }
        }

        public void OnGamePrepareTimerStarted()
        {
            _gamePrepareTimerExpired.Value = false;
            _gamePrepareTimerStarted.Value = true;
        }

        public void OnGamePrepareTimerExpired()
        {
            _gamePrepareTimerExpired.Value = true;
            _gamePrepareTimerStarted.Value = false;
        }

        public void OnGameRoundTimerInitialized(FP roundTime)
        {
            _gameDurationTimer.Value = roundTime.AsFloat;
        }
    }
}