using Core.Network.Interface;
using Core.Quantum;
using Cysharp.Threading.Tasks;
using GameUI.Base;
using GameUI.Routers;
using GameUI.ViewModels.Components;
using GameUI.Views.Popups;
using Gimmebreak.Backbone.Tournaments;
using System.Diagnostics;
using UniRx;
using Utilities.Extensions;

namespace GameUI.ViewModels.Screens
{
    public class TournamentScreenViewModel : ScreenViewModel
    {
        private readonly QuantumSessionLaunchCommand _launchCommand;
        private readonly TournamentScreenRouter _router;

        public ReactiveCommand ReconnectCommand { get; } = new(); // Initialize and Relogin, for updating data
        public ReactiveCommand BackCommand { get; } = new(); // Exit tournament
        public ReactiveCommand LeaveTournamentCommand { get; } // return to main menu
        public ReactiveCommand EmptyCommand { get; } // only to close popup
        public MatchmakingViewModel Matchmaking { get; }
        public PrivateGameCreationViewModel PrivateGame { get; }
        public PopupsFactory PopupsFactory { get; } // all popup in tournament use this
        public IReactiveProperty<bool> Spinner { get; }
        public UserViewModel User { get; }
        public IMatchmaker localMatchmaker;

        public TournamentScreenViewModel
        (
            TournamentScreenRouter router,
            MatchmakingViewModel matchmakingViewModel,
            PrivateGameCreationViewModel privateGameCreationViewModel,
            IMatchmaker matchmaker,
            QuantumSessionLaunchCommand launchCommand, PopupsFactory popupsFactory,
             UserViewModel user,
               RegionsViewModel regions
        )
        {
            Matchmaking = matchmakingViewModel;
            PrivateGame = privateGameCreationViewModel;
            PopupsFactory = popupsFactory;
            Spinner = new ReactiveProperty<bool>(false);
            localMatchmaker = matchmaker;

            _launchCommand = launchCommand;
            _router = router;
            User = user;

            BackCommand.Subscribe(_ =>
            {
                matchmaker.Disconnect();
                router.Back().Forget();
            }).AddTo(Disposables);

            EmptyCommand = new ReactiveCommand();
            EmptyCommand.Subscribe(_ =>
            {
                PopupsFactory.ClosePopup<SimplePopupView>();
            }).AddTo(Disposables);

            LeaveTournamentCommand = new ReactiveCommand();
            LeaveTournamentCommand.Subscribe(_ =>
            {
                PopupsFactory.ClosePopup<SimplePopupView>();
                BackToMenu();
            }).AddTo(Disposables);

            matchmaker.IsRoomReady.WhenTrue().Subscribe(b => { LaunchGame().Forget(); }).AddTo(Disposables);

            ReconnectCommand.Subscribe(_ =>
            {
                TournamentSingleton.instance.listScreen.DisableButtonRefresh(true);

                string usernameToConnect = "";
#if AI_BUILD
                usernameToConnect = $"Player[{Guid.NewGuid().ToString()[..8]}]";
#else
                usernameToConnect = user.Username.Value;
#endif
                UnityEngine.Debug.Log("ReconnectCommand");
                PopupsFactory.OpenPopup<ConnectionPopupView, string>(string.Format("Refreshing Tournament"));
                matchmaker.Connect(regions.SelectedRegion.Value.Code, usernameToConnect).ToObservable().Subscribe(
                    status =>
                    {
                        if (status.Connected)
                        {
                            TournamentSingleton.instance.listScreen.RefreshList();
                        }
                        else
                        {
                            LeaveTournamentCommand.Execute();
                        }
                        PopupsFactory.ClosePopup<ConnectionPopupView>();
                        TournamentSingleton.instance.listScreen.DisableButtonRefresh(false);
                    });
            }).AddTo(Disposables);
        }

        private async UniTask LaunchGame()
        {
            Spinner.Value = true;
            await _launchCommand.Execute();
            await _router.GotoRoom();
            Spinner.Value = false;
        }

        public void DisconnectedPopup()
        {
            PopupsFactory.
           OpenPopup<SimplePopupView, (string Text, string ButtontText, ReactiveCommand Command)>
           (("You have been disconnected", "Main menu", LeaveTournamentCommand));
        }

        public void MatchClosePopup()
        {
           PopupsFactory.
           OpenPopup<SimplePopupView, (string Text, string ButtontText, ReactiveCommand Command)>
           (("Tournament match is closed", "Main menu", LeaveTournamentCommand));
        }

        public void RoomFullPopup()
        {
            PopupsFactory.
            OpenPopup<SimplePopupView, (string Text, string ButtontText, ReactiveCommand Command)>
            (("Tournament is full", "Okay", EmptyCommand));
        }

        public void RegistrationIsClosedPopup()
        {
            PopupsFactory.
            OpenPopup<SimplePopupView, (string Text, string ButtontText, ReactiveCommand Command)>
            (("Registration is currently closed", "Okay", EmptyCommand));
        }

        private void BackToMenu()
        {
            TournamentSingleton.instance.backButton.onClick.Invoke();
        }
    }
}
