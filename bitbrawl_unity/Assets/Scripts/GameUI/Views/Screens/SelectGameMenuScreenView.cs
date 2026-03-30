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
    public class SelectGameMenuScreenView : MonoView<SelectGameMenuScreenViewModel>
    {
        [SerializeField]
        private JoinRoomButtonView _joinRoomButtonView;

        [SerializeField]
        private CreateRoomButtonView _createRoomButtonView;

        [SerializeField]
        private MatchmakingButtonView _matchmakingButtonView;

        private TournamentButtonView _tournamentButtonView;

        [SerializeField]
        private CanvasGroup _buttonCanvasGroup;

        [SerializeField]
        private Button _backButton;

        [SerializeField]
        private Button _tournamentButton;

        [SerializeField] 
        private SoundClipAsset _backButtonSound;

        [SerializeField]
        private CanvasGroup _optionCanvasGroup;

        [SerializeField]
        private Button _backOptionButton;

        [SerializeField]
        private GameModeButtonView[] _gameModeButtonView;
        private TournamentShowUI _tournamentShowUI;

        protected override void OnBind(CompositeDisposable disposables)
        {
            EnableOptionPanel(false);
            _backButton.onClick.AddListener((() => AudioManager.Play(_backButtonSound)));
            ViewModel.BackCommand.BindTo(_backButton).AddTo(disposables);

            _backOptionButton.onClick.AddListener((() => AudioManager.Play(_backButtonSound)));
            _backOptionButton.onClick.AddListener((() => EnableOptionPanel(false)));

            ReactiveCommand CreateRoomCommand = new();
            CreateRoomCommand.Subscribe(_ =>
                   ShowGameModeOption(disposables)
           ).AddTo(disposables);

            _joinRoomButtonView.BindViewModel((ViewModel.PrivateGame.JoinCommand, ViewModel.PopupsFactory))
                .AddTo(disposables);
            _createRoomButtonView.BindViewModel(CreateRoomCommand).AddTo(disposables);
            _matchmakingButtonView.BindViewModel(ViewModel.Matchmaking).AddTo(disposables);


            //_tournamentButtonView.BindViewModel(ViewModel.PrivateGame.CreateCommand).AddTo(disposables);
           // _tournamentButton.onClick.AddListener((() => AudioManager.Play(_backButtonSound)));
            _tournamentButton.onClick.AddListener((() => _tournamentShowUI.ShowTournamentUI()));

            //ViewModel.BackCommand.BindTo(_tournamentButton).AddTo(disposables);



            var somethingIsLoading = Observable.CombineLatest
            (
                ViewModel.PrivateGame.JoinCommand.CanExecute.Invert(),
                ViewModel.PrivateGame.CreateCommand.CanExecute.Invert(),
                ViewModel.Matchmaking.JoinQueueCommand.CanExecute.Invert(),
                ViewModel.Matchmaking.LeaveQueueCommand.CanExecute.Invert()
            ).Select(x => x.Any(y => y));

            somethingIsLoading.Invert().Subscribe(_buttonCanvasGroup.SetInteractable).AddTo(disposables);

            ViewModel.Matchmaking.InQueue.Subscribe(inQueue =>
            {
                _joinRoomButtonView.GetComponent<CanvasGroup>().SetInteractable(!inQueue);
                _createRoomButtonView.GetComponent<CanvasGroup>().SetInteractable(!inQueue);
            }).AddTo(disposables);

            ViewModel.Spinner.WhenTrue()
                .Subscribe(
                    _ => ViewModel.PopupsFactory.OpenPopup<ConnectionPopupView, string>("Joining match..."))
                .AddTo(disposables);

            ViewModel.Spinner.WhereFalse().Subscribe(_ => ViewModel.PopupsFactory.ClosePopup<ConnectionPopupView>())
                .AddTo(disposables);
        }

        void ShowGameModeOption(CompositeDisposable disposables)
        {
            EnableOptionPanel(true);
            for (var i = 0; i < _gameModeButtonView.Length; i++)
            {
                _gameModeButtonView[i].BindViewModel(ViewModel.PrivateGame.CreateCommand).AddTo(disposables);
            }
        }

        void EnableOptionPanel(bool isEnable)
        {
            _optionCanvasGroup.alpha = (isEnable ? 1 : 0);
            _optionCanvasGroup.blocksRaycasts = isEnable;
            _optionCanvasGroup.interactable = isEnable;
        }
    }
}