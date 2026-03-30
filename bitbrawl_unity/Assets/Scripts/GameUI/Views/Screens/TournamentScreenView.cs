using System.Linq;
using GameUI.Base;
using GameUI.Base.Extension;
using GameUI.ViewModels.Screens;
using GameUI.Views.Components;
using GameUI.Views.Popups;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;

namespace GameUI.Views.Screens
{
    public class TournamentScreenView : MonoView<TournamentScreenViewModel>
    {

        [SerializeField]
        private CanvasGroup _screenCanvasGroup;

        [SerializeField]
        private Button _backButton;

        [SerializeField]
        private SoundClipAsset _backButtonSound;

        [SerializeField]
        private GameObject _tournamentUI;

        [SerializeField]
        private TournamentUsernameBlock _usernameBlock;

        TournamentSingleton tournamentSingleton;

        protected override void OnBind(CompositeDisposable disposables)
        {
            ShowTournamentUI();

            _backButton.onClick.AddListener((() => AudioManager.Play(_backButtonSound)));
            ViewModel.BackCommand.BindTo(_backButton).AddTo(disposables);
            ViewModel.BackCommand.BindTo(tournamentSingleton.backButton).AddTo(disposables);
            ViewModel.ReconnectCommand.BindTo(tournamentSingleton.listScreen.refreshButton).AddTo(disposables);

            var somethingIsLoading = Observable.CombineLatest
            (
                ViewModel.PrivateGame.JoinCommand.CanExecute.Invert(),
                ViewModel.PrivateGame.CreateCommand.CanExecute.Invert(),
                ViewModel.Matchmaking.JoinQueueCommand.CanExecute.Invert(),
                ViewModel.Matchmaking.LeaveQueueCommand.CanExecute.Invert()
            ).Select(x => x.Any(y => y));

            somethingIsLoading.Invert().Subscribe(_screenCanvasGroup.SetInteractable).AddTo(disposables);

            ViewModel.Spinner.WhenTrue()
                .Subscribe(
                    _ => ViewModel.PopupsFactory.OpenPopup<ConnectionPopupView, string>("Joining match..."))
                .AddTo(disposables);

            ViewModel.Spinner.WhereFalse().Subscribe(_ => ViewModel.PopupsFactory.ClosePopup<ConnectionPopupView>())
                .AddTo(disposables);

            _usernameBlock.BindViewModel(ViewModel.User).AddTo(disposables);
        }

        public void ShowTournamentUI()
        {
            tournamentSingleton = TournamentSingleton.instance;

            if (tournamentSingleton == null)
            {
                GameObject tournamentCanvasPrefab = Instantiate(_tournamentUI);
                tournamentSingleton = tournamentCanvasPrefab.GetComponent<TournamentSingleton>();
            }
            tournamentSingleton.SetActive(true, true);

            _tournamentUI.SetActive(true);
            tournamentSingleton.screenView = ViewModel;
            tournamentSingleton.popupsFactory = ViewModel.PopupsFactory;
            _usernameBlock = tournamentSingleton.seasonStatsScreen.usernameBlock;

        }

    }
}
