using System.Collections.Generic;
using System.Threading.Tasks;
using Core.Network.Interface;
using Core.Quantum;
using Gameplay.Room.Mediator;
using Gameplay.ScriptableObjects;
using GameUI.Base;
using GameUI.Routers;
using GameUI.ViewModels.Components;
using GameUI.Views.Popups;
using Photon.Deterministic;
using Quantum;
using UniRx;
using UnityEngine;
using Zenject;
using Utilities.Extensions;

namespace GameUI.ViewModels.Screens
{
    public class RoomScreenViewModel : ScreenViewModel, IRoomCallbacksObserver
    {
        private readonly ReactiveProperty<bool> _allPlayersReady = new();
        private readonly ReactiveProperty<bool> _canPickCharacters = new();

        private readonly QuantumSessionDestroyCommand _destroyCommand;
        private readonly ReactiveDictionary<PlayerRef, RoomPlayerViewModel> _players = new();

        private readonly IRoomUIQuantumMediator _quantumMediator;
        private readonly ReactiveProperty<float> _readyTimer = new();
        private readonly PlaceholderFactory<PlayerRef, int, RoomPlayerViewModel> _roomPlayerFactory;
        private readonly RoomRouter _router;
        private readonly ReactiveProperty<bool> _timerActiveStatus = new();

        public readonly PopupsFactory PopupsFactory;

        public IReadOnlyReactiveProperty<bool> AllPlayersReady => _allPlayersReady;
        public IReadOnlyReactiveProperty<bool> TimerActiveStatus => _timerActiveStatus;
        public ReactiveProperty<bool> UpdateReadyStateForPlayer = new ();

        public IReadOnlyReactiveProperty<float> ReadyTimer => _readyTimer;
        public ReactiveProperty<string> RoomJoinCode { get; }
        public ReactiveCommand LeaveRoomCommand { get; }

        public ReactiveProperty<RoomPlayerViewModel> LocalPlayer { get; } = new();
        public IReadOnlyReactiveDictionary<PlayerRef, RoomPlayerViewModel> Players => _players;
        public IEnumerable<CharacterContainer> Characters { get; }
        public ReactiveProperty<int> SpectatorsCount = new();

        public ReactiveCommand<(PlayerRef, bool)> UpdateReadyCommand { get; } = new();

        public ReactiveCommand<(PlayerRef, int)> UpdateSelectIndexCommand { get; } = new();

        public ReactiveProperty<bool> PlayerLeftGameTrigger { get; } = new();
        public ReactiveProperty<bool> PlayerUnableJoinQueueTrigger { get; } = new();
        public ReactiveProperty<bool> CharacterSelectTimerTrigger { get; } = new();

        public IReadOnlyReactiveProperty<bool> CanPickCharacters => _canPickCharacters;

        private readonly IMatchmaker _matchmaker;

        public ReactiveProperty<bool> IsMasterClient;
        public ReactiveProperty<bool> IsMatchmaking;
        public ReactiveProperty<bool> WaitingForPlayer;

        private string currentRoomJoinCode;

        public RoomScreenViewModel(IRoomUIQuantumMediator mediator, RoomRouter router, IMatchmaker matchmaker,
            PlaceholderFactory<PlayerRef, int, RoomPlayerViewModel> roomPlayerFactory,
            ICharactersRepository charactersRepository, QuantumSessionDestroyCommand destroyCommand,
            PopupsFactory popupsFactory, INetworkCallbacksService callbacksService)
        {
            callbacksService.AddCallbacks(this);

            _router = router;
            _quantumMediator = mediator;
            _roomPlayerFactory = roomPlayerFactory;
            Characters = charactersRepository.GetAll();
            _destroyCommand = destroyCommand;
            PopupsFactory = popupsFactory;
            _matchmaker = matchmaker;

            LeaveRoomCommand = new ReactiveCommand();

            var roomJoinCode = matchmaker.Client.Value.CurrentRoom.IsVisible
                ? string.Empty
                : matchmaker.Client.Value.CurrentRoom.Name;

            RoomJoinCode = new ReactiveProperty<string>(roomJoinCode);

            _quantumMediator.SetObserver(this);

            foreach (var player in _quantumMediator.ActivePlayers)
                OnPlayerJoined(player.Key, player.Value);

            LeaveRoomCommand.Subscribe(_ =>
            {
                PopupsFactory.ClosePopup<SimplePopupView>();
                BackToMenu();
            }).AddTo(Disposables);

            UpdateReadyCommand.Subscribe(tuple =>
            {
                var playerViewModel = _players[tuple.Item1];
                UpdatePlayerState(tuple.Item1, playerViewModel.SelectedIndex.Value % 100, -1, tuple.Item2);
            }).AddTo(Disposables);

            UpdateSelectIndexCommand.Subscribe(tuple =>
            {
                var playerViewModel = _players[tuple.Item1];
                UpdatePlayerState(tuple.Item1, tuple.Item2, -1, playerViewModel.IsReady.Value);
            }).AddTo(Disposables);

            Disposables.Add(Disposable.Create(() =>
            {
                _quantumMediator.SetObserver(null);
                callbacksService.RemoveCallbacks(this);
            }));

            IsMasterClient = _matchmaker.IsMasterClient;
            IsMatchmaking = _matchmaker.IsMatchmaking;
            WaitingForPlayer = new ReactiveProperty<bool>(_matchmaker.IsMatchmaking.Value);

            _matchmaker.PlayerLeftRoomInMatchmaking.WhenTrue().Subscribe(_ => PlayerLeftGameTrigger.Value = true);
            CharacterSelectTimerTrigger.Value = false;
        }

        public void OnPlayerJoined(PlayerRef player, int selectedIndex, bool isBot = false)
        {
            if (Players.ContainsKey(player))
            {
                _players[player].IsRemoved.Value = false;
                return;
            }
            _canPickCharacters.Value = true;

            _matchmaker.SetHashedPlayer(player);
            if (isBot) _matchmaker.IsBotMatch.Value = true;

            var viewModel = _roomPlayerFactory.Create(player, selectedIndex).AddTo(Disposables);

            if (viewModel.IsLocalPlayer.Value)
            {
                Debug.Log("viewModel assigned.");
                LocalPlayer.Value = viewModel;
            }

            _players.Add(player, viewModel);
        }

        public void OnPlayerLeft(PlayerRef player, bool isBot)
        {
            if (!isBot) PlayerLeftGameTrigger.Value = true;
            if (_players.ContainsKey(player)) _players[player].IsRemoved.Value = true;
            _players.Remove(player);
        }

        public void OnPlayerUpdate(PlayerRef player, int selectedIndex, bool isReady, bool isBot)
        {
            if (!_players.ContainsKey(player))
            {
                return;
            }

            _players[player].SelectedIndex.Value = selectedIndex;
            _players[player].IsReady.Value = isReady;
            _players[player].IsBot.Value = isBot;

            if (LocalPlayer.Value != null)
            {
                _canPickCharacters.Value = !LocalPlayer.Value.IsReady.Value;
            }

            try
            {
                UpdateReadyStateForPlayer.Value = !UpdateReadyStateForPlayer.Value;
            }
            catch(System.Exception err)
            {
                Debug.Log("UpdateReadyStateForPlayer.Value = !UpdateReadyStateForPlayer.Value; execption");
            }
        }

        public void OnAllPlayersReady()
        {
            _allPlayersReady.Value = true;
            _matchmaker.CloseRoom();
        }

        private async void StartLocalTimer(int time)
        {
            _timerActiveStatus.Value = true;
            _readyTimer.Value = time;
            await Task.Delay(time * 1000);
            if(time > 0)
                StartLocalTimer(--time);
        }
        

        public void OnTimerStarted(FP value)
        {
            _timerActiveStatus.Value = true;
            _readyTimer.Value = Mathf.Clamp(value.AsFloat, 0, float.MaxValue);
        }

        public void OnTimerUpdate(FP value)
        {
            if (value.AsFloat < 1)
            {
                _timerActiveStatus.Value = false;

                return;
            }
            if (value.AsFloat > 5 && _matchmaker.IsMatchmaking.Value && WaitingForPlayer.Value)
            {
                PlayerUnableJoinQueueTrigger.Value = true;
                WaitingForPlayer.Value = false;
            }

            _readyTimer.Value = Mathf.Clamp(value.AsFloat, 0, float.MaxValue);
        }

        public async void OnTimerExpired()
        {
            await _router.GotoGame();
            Dispose();
        }

        public void OnCharacterSelectExpired()
        {
            CharacterSelectTimerTrigger.Value = true;
        }

        private async void BackToMenu()
        {
            _quantumMediator.SetObserver(null);
            await _destroyCommand.Execute();
        }

        public void UpdatePlayerState(PlayerRef player, int characterIndex, int teamIndex, bool isReady)
        {
            _quantumMediator.UpdateSelectedIndex(player, characterIndex, teamIndex, isReady);
        }

        public void UpdateBotPlayer(int teamIndex, int characterIndex, int playerIndex, bool isAdd)
        {
            _quantumMediator.ManageBot(teamIndex, characterIndex, playerIndex, isAdd);
            if (isAdd)
            {
                _matchmaker.CloseRoom();
                currentRoomJoinCode = RoomJoinCode.Value;
                RoomJoinCode.Value = null;
                _matchmaker.IsBotMatch.Value = true;
            }
            else if (!isAdd)
            {
                _matchmaker.OpenRoom();
                RoomJoinCode.Value = currentRoomJoinCode;
            }
        }

        public int GetGameMode()
        {
            return _matchmaker.GameMode.Value;
        }

        public void OnSpectatorUpdate(int count)
        {
            Debug.Log("SpectatorCount " + count);
            SpectatorsCount.Value = count;
        }

        public bool IsInTournament()
        {
            return _matchmaker.IsTournamentMatch.Value;
        }
    }
}