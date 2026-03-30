using System;
using Core.Audio;
using GameUI.Base;
using GameUI.ViewModels.Screens;
using GameUI.Views.Components;
using GameUI.Views.Popups;
using System;
using System.Threading;
using System.Threading.Tasks;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace GameUI.Views.Screens
{
    public class MainMenuScreenView : MonoView<MainMenuScreenViewModel>
    {
        [Inject] public IAudioManager AudioManager { get; private set; }

        [SerializeField]
        private Button _playButton;
        [SerializeField]
        private Button _casualPlayButton;
        [SerializeField]
        private Button _tournamentButton;
        [SerializeField]
        private Button _controlsButton;
        [SerializeField]
        private Button _languageButton;
        [SerializeField]
        private Button _rankingButton;
        [SerializeField]
        private Button _settingsButton;
        [SerializeField]
        private ServersDropdownView _serversDropdownView;
        [SerializeField]
        private MainMenuUsernameBlock _usernameBlock;

        [SerializeField]
        private GameObject _rankingPrefab;

        [Space]
        [SerializeField] private SoundClipAsset _playButtonSound;
        [SerializeField] private SoundClipAsset _settingsButtonSound;
        [SerializeField] private SoundClipAsset _serverButtonSound;
        [SerializeField] private SoundClipAsset _editButtonSound;
        [SerializeField] private SoundClipAsset _saveButtonSound;
        [SerializeField] private SoundClipAsset _cancelButtonSound;

        [SerializeField] private SoundClipAsset _ambientMenuMusic;
        private IAudioManager _audioManager;

        private CompositeDisposable _disposables = new CompositeDisposable();

        [Inject]
        public void Construct(IAudioManager audioManager)
        {
            _audioManager = audioManager;
        }

        protected override void OnBind(CompositeDisposable disposables)
        {
            OnGreetingsOpened();
            ViewModel.OpenGamesCommand.BindTo(_playButton).AddTo(disposables);
            ViewModel.CasualPlayCommand.BindTo(_casualPlayButton).AddTo(disposables);
            ViewModel.TournamentCommand.BindTo(_tournamentButton).AddTo(disposables);
            _playButton.onClick.AddListener(OpenGamesClick);
            _casualPlayButton.onClick.AddListener(OpenGamesClick);

            ViewModel.OpenControlsCommand.BindToOnClick(_controlsButton, OpenGameControls).AddTo(disposables);

            //_controlsButton.OnClickAsObservable().Subscribe(OpenGameControls);

            ViewModel.MenuCommand.BindTo(_settingsButton).AddTo(disposables);

            //ViewModel.OpenSettingsCommand.BindToOnClick(_settingsButton, OpenGameSettings).AddTo(disposables);

            ViewModel.OpenRankingCommand.BindToOnClick(_rankingButton, OpenRankings).AddTo(disposables);

            ViewModel.OpenLanguageCommand.BindToOnClick(_languageButton, OpenLanguage).AddTo(disposables);

            _serversDropdownView.BindViewModel(ViewModel.Regions).AddTo(disposables);
            _usernameBlock.BindViewModel(ViewModel.User).AddTo(disposables);
            _usernameBlock.SetupSounds(_editButtonSound, _saveButtonSound, _cancelButtonSound);

            _serversDropdownView.OnDropdownClick += (() =>
            {
                _audioManager.Play(_serverButtonSound);
            });


#if !UNITY_EDITOR && UNITY_WEBGL
            if (WebGLNative.WebGLStatus.isMobile())
            {
                ViewModel.PopupsFactory
                    .OpenPopup<SimplePopupView, (string Text, string ButtontText, ReactiveCommand
                        Command)>(("The game doesn't support mobile browsers!.", "Exit game", ViewModel.ExitGameCommand as ReactiveCommand)).AddTo(disposables);
            }
#endif

            if (TournamentMatchHandler.instance.ReturningToMatchMenu())
            {
                _tournamentButton.onClick.Invoke();
            }
            Invoke("AwakeStaticLoaderScreen", 1);
        }

        void AwakeStaticLoaderScreen()
        {
            GameObject staticLoaderImage = GameObject.FindGameObjectWithTag("StaticLoaderImage");
            Debug.Log("Static " + staticLoaderImage);
            if (staticLoaderImage != null)
            {
                staticLoaderImage.GetComponent<Image>().enabled = true;
            }
        }

        void OpenRankingPage()
        {
            var ranking = Instantiate(_rankingPrefab, new Vector3(0, 0, 0), Quaternion.identity);
            var RankingComponent = ranking.GetComponent<Ranking>();
            RankingComponent.backButton.GetComponent<Button>().onClick.AddListener(() => Destroy(ranking.gameObject));
            RankingComponent.playerselfRankPlayerName.text = PlayerPrefs.GetString("Username", $"Player[{Guid.NewGuid().ToString()[..8]}]");
            RankingComponent.playerselfRankScore.text = PlayerPrefs.GetInt("Score", 0).ToString();
            RankingComponent.playerselfRankNumber.text = PlayerPrefs.GetInt("RankNumber", 7363).ToString();
            ViewModel.PopupsFactory.ClosePopup<ConnectionPopupView>();
        }

        void OpenRankings(Unit _)
        {
            //_audioManager.Play(_settingsButtonSound);
            //ViewModel.PopupsFactory.OpenPopup<ConnectionPopupView, string>("Loading...");
            //Invoke("OpenRankingPage", 1f);

            var closePopupCommand = new ReactiveCommand();
            ViewModel.PopupsFactory
                                    .OpenPopup<SimplePopupView, (string Text, string ButtontText, ReactiveCommand
                                        Command
                                        )>(("Coming soon!", "Close", closePopupCommand));
            
            closePopupCommand.Subscribe(_ => ViewModel.PopupsFactory.ClosePopup<SimplePopupView>()).AddTo(_disposables);
        }

        void OpenLanguage(Unit _)
        {
            _audioManager.Play(_settingsButtonSound);
            var closePopupCommand = new ReactiveCommand();
            ViewModel.PopupsFactory
                                    .OpenPopup<SimplePopupView, (string Text, string ButtontText, ReactiveCommand
                                        Command
                                        )>(("Coming soon!", "Close", closePopupCommand));

            closePopupCommand.Subscribe(_ => ViewModel.PopupsFactory.ClosePopup<SimplePopupView>()).AddTo(_disposables);
        }

        void OpenGameControls(Unit _)
        {
            _audioManager.Play(_settingsButtonSound);
            OnGameControlsOpened();
            ViewModel.PopupsFactory.OpenPopup<ControlsInfoPopupView, PopupsFactory>(ViewModel.PopupsFactory)
                .AddTo(_disposables);
        }

        private void OpenGamesClick()
        {
            _audioManager.Play(_playButtonSound);
        }

        private void OnGreetingsOpened()
        {
            _audioManager.StopAll();
            _audioManager.Play(_ambientMenuMusic); //Uncomment later! Need to fix! 12-14-23
        }

        private void OnGameControlsOpened()
        {
            _audioManager.Play(_settingsButtonSound);
        }

        private void OnGameSettingsOpened()
        {
            _audioManager.Play(_settingsButtonSound);
        }

    }
}