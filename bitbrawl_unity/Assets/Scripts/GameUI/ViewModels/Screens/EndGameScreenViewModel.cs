using Core.Network;
using Core.Network.Interface;
using Core.Quantum;
using Cysharp.Threading.Tasks;
using Gameplay.EndGame;
using Gameplay.EndGame.Mediator;
using Gameplay.ScriptableObjects;
using GameUI.Base;
using GameUI.Routers;
using GameUI.ViewModels.Components;
using GameUI.ViewModels.Popups;
using Photon.Realtime;
using Quantum;
using UniRx;
using UnityEngine;
using Zenject;

namespace GameUI.ViewModels.Screens
{
    public class EndGameScreenViewModel : ScreenViewModel, IOnPlayerLeftRoom
    {
        private readonly ReactiveProperty<bool> _canRematch;
        private readonly ReactiveCollection<CharacterDisplayViewModel> _characterDisplay;

        private readonly ReactiveCollection<PlayerStatsViewModel> _playerStats;
        private readonly ReactiveProperty<bool> _showRematchPopup;
        private readonly ReactiveProperty<bool> _showRematchWaitButton;
        public readonly IReadOnlyReactiveProperty<bool> CanRematch;
        public readonly IReadOnlyReactiveProperty<bool> IsLocalPlayerWin;
        public readonly PopupsFactory PopupFactory;
        public readonly RematchPopupViewModel RematchPopupViewModel;
        public readonly IReadOnlyReactiveProperty<bool> ShowRematchPopup;
        public readonly IReadOnlyReactiveProperty<bool> ShowRematchWaitButton;

        private ReactiveProperty<PlayerRef> _localPlayerRef;

        public IReadOnlyReactiveCollection<PlayerStatsViewModel> PlayerStats => _playerStats;
        public IReactiveCollection<CharacterDisplayViewModel> CharacterDisplay => _characterDisplay;
        public ReactiveCommand RematchCommand { get; } = new();

        public ReactiveCommand HomeCommand { get; } = new();

        public EndGameScreenViewModel
        (IMatchmaker matchmaker,
            IEndGameQuantumMediator endGameMediator,
            PlaceholderFactory<PlayerEndGameData, PlayerStatsViewModel> playerStatsFactory,
            PlaceholderFactory<PlayerEndGameData, CharacterContainer, CharacterDisplayViewModel>
                characterDisplayFactory, INetworkCallbacksService callbacksService,
            CasualPlayRouter casualPlayRouter, QuantumSessionDestroyCommand destroyCommand,
            PopupsFactory popupsFactory, RematchPopupViewModel rematchPopupViewModel)
        {
            callbacksService.AddCallbacks(this);

            Disposable.Create(() => callbacksService.RemoveCallbacks(this)).AddTo(Disposables);

            _playerStats = new ReactiveCollection<PlayerStatsViewModel>().AddTo(Disposables);
            _characterDisplay = new ReactiveCollection<CharacterDisplayViewModel>().AddTo(Disposables);
            _canRematch = new ReactiveProperty<bool>(
                !matchmaker.IsTournamentMatch.Value &&
                !TournamentMatchHandler.instance.IsSpectator()
                ).AddTo(Disposables);
            _showRematchWaitButton = new ReactiveProperty<bool>().AddTo(Disposables);
            _showRematchPopup = new ReactiveProperty<bool>().AddTo(Disposables);

            var localPlayer = matchmaker.Client.Value.LocalPlayer;
            var isLocalPlayerWin = new ReactiveProperty<bool>().AddTo(Disposables);

            endGameMediator.PlayersData.ObserveAdd().Subscribe(PlayerAdded).AddTo(Disposables);
            endGameMediator.RematchReadyCommand.Subscribe(_ =>
                casualPlayRouter.GotoRoom().ToObservable().AsUnitObservable()).AddTo(Disposables);

            endGameMediator.RematchRequestCommand
                .Subscribe(RematchRequestCallback)
                .AddTo(Disposables);

            PopupFactory = popupsFactory;
            CanRematch = _canRematch;
            IsLocalPlayerWin = isLocalPlayerWin;
            ShowRematchPopup = _showRematchPopup;
            ShowRematchWaitButton = _showRematchWaitButton;
            RematchPopupViewModel = rematchPopupViewModel;

            HomeCommand.Subscribe(GoHome).AddTo(Disposables);

            RematchCommand.Subscribe(Rematch).AddTo(Disposables);

            void PlayerAdded(CollectionAddEvent<PlayerEndGameData> player)
            {
                var playerStats = playerStatsFactory.Create(player.Value);

                _playerStats.Add(playerStats);

                _characterDisplay.Add(characterDisplayFactory.Create(playerStats.Stats.Value,
                    playerStats.Character.Value));

                if (player.Value.PlayerID == null || player.Value.PlayerID.Value != localPlayer.ActorNumber || player.Value.IsBot)
                {
                    return;
                }
               
                isLocalPlayerWin.Value = player.Value.IsWinner;
                _localPlayerRef = new ReactiveProperty<PlayerRef>(player.Value.PlayerRef);

                if (player.Value.IsWinner)
                {
                    int score = PlayerPrefs.GetInt("Score", 0);
                    score++;
                    PlayerPrefs.SetInt("Score", score);
                    int rankNumber = PlayerPrefs.GetInt("RankNumber", 7363);
                    rankNumber -= Random.Range(12, 35);
                    PlayerPrefs.SetInt("RankNumber", rankNumber);
                    //Debug.Log("there is a win!!");
                }

                //Debug.Log("isLocalPlayerWin.Value = player.Value.IsWinner;");
                //Debug.Log(player.Value.IsWinner);
            }

            void RematchRequestCallback(RematchRequestData value)
            {
                _showRematchPopup.Value = false;

                if (value.Request == RematchRequestType.Requested)
                {
                    if (_localPlayerRef == null)
                    {
                        return;
                    }

                    _showRematchWaitButton.Value = _localPlayerRef.Value == value.Requester;
                    _showRematchPopup.Value = _localPlayerRef.Value != value.Requester;
                }
                else if (value.Request == RematchRequestType.Canceled)
                {
                    _showRematchWaitButton.Value = false;
                }
            }

            void GoHome(Unit _)
            {
                destroyCommand.Execute().Forget();
                var staticLoaderImageGameObject = GameObject.FindGameObjectsWithTag("StaticLoaderImage");
                foreach (GameObject staticLoader in staticLoaderImageGameObject)
                {
                    staticLoader.GetComponent<UnityEngine.UI.Image>().enabled = true;
                }
            }

            void Rematch(Unit _)
            {
                endGameMediator.Rematch(_localPlayerRef.Value);
            }
        }

        public void OnPlayerLeftRoom(Player otherPlayer)
        {
            _canRematch.Value = false;
            _showRematchWaitButton.Value = false;
            _showRematchPopup.Value = false;
        }
    }
}