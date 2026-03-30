using System.Collections.Generic;
using System.Linq;
using Gameplay.Game;
using Gameplay.Game.Player;
using GameUI.Base;
using GameUI.EssentialComponents;
using GameUI.ViewModels.Components;
using GameUI.ViewModels.Screens;
using GameUI.Views.Components;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;

namespace GameUI.Views.Screens
{
    public class GameScreenView : MonoView<GameScreenViewModel>
    {
        [SerializeField]
        private CameraController _cameraController;
        [SerializeField]
        private List<GamePlayerBlockView> _players;

        [SerializeField]
        private List<PlayerTrackerView> _trackers;

        [SerializeField]
        private CountdownTimer _gameStartTimer;

        [SerializeField]
        private CountdownTimer _gameDurationTimer;

        [SerializeField]
        private VisibleToggleState _brawlText;

        [SerializeField]
        private Button _menuButton;

        [SerializeField]
        private Canvas _canvas;

        [SerializeField] 
        private SoundClipAsset _ambience;

        [SerializeField] 
        private SoundClipAsset _uiClickSound;

        [SerializeField]
        private GameObject _mobileLightAttackButton;

        [SerializeField]
        private GameObject _mobileHeavyAttackButton;

        [SerializeField]
        private GameObject _mobileSpecialAttackButton;

        [SerializeField]
        private GameObject _mobileJumpButton;

        [SerializeField]
        private GameObject _mobileDashButton;

        [SerializeField]
        private GameObject _mobileJoystick;

        [SerializeField]
        private GamePlayerBlockView _prefabUIHPLeft;
        [SerializeField]
        private GamePlayerBlockView _prefabUIHPRight;
        [SerializeField]
        private Transform [] _spawnPositionHPLeft;
        [SerializeField]
        private Transform [] _spawnPositionHPRight;
        private int _leftTeamIndex= 0;
        private int _rightTeamIndex= 0;
        private int _indexPlayer= 0;

        [SerializeField]
        private List<SoundClipAsset> _gameStartTimerSounds;
        private int previousGameStartTimer;

        [System.Serializable]
        class MobileControllerUISet
        {
            public string CharacterName;
            public Sprite LightAttack;
            public Sprite HeavyAttack;
            public Sprite SpecialAttack;
            public Sprite JoystickBg;
            public Sprite JoystickHandle;
            public Sprite Jump;
            public Sprite Dash;
        }

        [SerializeField]
        private MobileControllerUISet defaultMobileControllerUISet;
        protected override void OnBind(CompositeDisposable disposables)
        {
            ViewModel.Players.ObserveAdd().Subscribe(BindViews).AddTo(disposables);

            ViewModel.GameStartTimer.SkipLatestValueOnSubscribe().Subscribe(UpdateStartTimer)
                .AddTo(disposables);

            ViewModel.GameDurationTimer
                .Subscribe(UpdateDurationTimer)
                .AddTo(disposables);

            ViewModel.GamePrepareTimerExpired
                .SkipLatestValueOnSubscribe().Invert()
                .Subscribe(_brawlText.SetState)
                .AddTo(disposables);

            ViewModel.GamePrepareTimerStarted.Subscribe(_gameStartTimer.gameObject.SetActive).AddTo(disposables);

            Gameplay.Game.GameInstaller.instance.SetPlayerCount(ViewModel.Matchmaker.GameMode.Value);

            ViewModel.MenuCommand.BindTo(_menuButton).AddTo(disposables);

            _menuButton.OnClickAsObservable().Subscribe(_ =>
            {
                AudioManager.Play(_uiClickSound);
            }).AddTo(disposables);

            _canvas.renderMode = RenderMode.ScreenSpaceCamera;
            _canvas.worldCamera = Camera.main;
            void BindViews(CollectionAddEvent<GamePlayerViewModel> player)
            {
                //Debug.Log("player.Value.CharacterInfo.Value.Name -> " + player.Value.CharacterInfo.Value.Name);
                //Local player.
                var isLocal = (player.Value.IsBot.Value) ? false : GlobalMatchmaker.Instance.matchmaker.GetHashedPlayer(player.Value.PlayerRef.Value).IsLocal ;
                if(isLocal)
                {
                    Debug.Log(player.Value);
                    Debug.Log(player.Value.CharacterInfo);
#if UNITY_EDITOR || UNITY_ANDROID || UNITY_IOS
                    UpdateMobileControllers();
#endif
                }
                //Debug.Log(isLocal + " -> " + player.Value.CharacterInfo.Value.Name);
                //if (player.Value.PlayerRef.Value == 0)
                //{
                //    UpdateMobileControllers(player.Value.CharacterInfo.Value.Name);
                //}

                //Debug.Log("spawn position "+ _spawnPositionIndex +" spawn value "+ player.Value.PlayerRef.Value);



                //spawn UI HP

                if (player.Value.playerTeam.Value%2 == 0)
                {

                    GamePlayerBlockView GPB = Instantiate(_prefabUIHPLeft, _spawnPositionHPLeft[_leftTeamIndex]);
                    GPB.gameObject.SetActive(true);
                    GPB.transform.SetParent(transform);
                    _players.Add(GPB);

                    _leftTeamIndex++;
                    GPB.gameObject.name = "0-"+_leftTeamIndex;
                }
                else if(player.Value.playerTeam.Value%2 == 1)
                {
                    GamePlayerBlockView GPB = Instantiate(_prefabUIHPRight, _spawnPositionHPRight[_rightTeamIndex]);
                    GPB.gameObject.SetActive(true);
                    GPB.transform.SetParent(transform);
                    _players.Add(GPB); 

                    _rightTeamIndex++;
                    GPB.gameObject.name = "1-"+_rightTeamIndex;
                }

                _players[_indexPlayer].BindViewModel(player.Value).AddTo(disposables);
                _trackers[_indexPlayer].BindViewModel(player.Value).AddTo(disposables);
                _indexPlayer++;
            }

            //Debug.Log(_players[0]);
            //Debug.Log(ViewModel.Players.Count);
            //ViewModel.Matchmaker.
            //Debug.Log(characterInfo.Name);

            //todo wth trash
            AudioManager.StopAll();
            AudioManager.Play(_ambience);

#if UNITY_EDITOR || UNITY_ANDROID || UNITY_IOS
            FixMobileMenuButtonRectTransform();
#endif


#if UNITY_EDITOR || UNITY_ANDROID || UNITY_IOS
            ShowMobileButtons();
#else
            hideMobileButtons();
#endif

            _cameraController = FindObjectOfType<CameraController>();
        }

#if UNITY_EDITOR || UNITY_ANDROID || UNITY_IOS
        private void UpdateMobileControllers()
        {
            _mobileJoystick.transform.GetChild(0).GetComponent<Image>().sprite = defaultMobileControllerUISet.JoystickBg;
            _mobileJoystick.transform.GetChild(0).transform.GetChild(0).GetComponent<Image>().sprite = defaultMobileControllerUISet.JoystickHandle;
            _mobileLightAttackButton.GetComponent<Image>().sprite = defaultMobileControllerUISet.LightAttack;
            _mobileHeavyAttackButton.GetComponent<Image>().sprite = defaultMobileControllerUISet.HeavyAttack;
            _mobileSpecialAttackButton.GetComponent<Image>().sprite = defaultMobileControllerUISet.SpecialAttack;
            _mobileJumpButton.GetComponent<Image>().sprite = defaultMobileControllerUISet.Jump;
            _mobileDashButton.GetComponent<Image>().sprite = defaultMobileControllerUISet.Dash;
        }
#endif


#if UNITY_EDITOR || UNITY_ANDROID || UNITY_IOS
        private void ShowMobileButtons()
        {
            _mobileDashButton.SetActive(true);
            _mobileHeavyAttackButton.SetActive(true);
            _mobileJumpButton.SetActive(true);
            _mobileLightAttackButton.SetActive(true);
            _mobileSpecialAttackButton.SetActive(true);
            _mobileJoystick.SetActive(true);
        }
#else
        private void hideMobileButtons()
        {
            _mobileDashButton.SetActive(false);
            _mobileHeavyAttackButton.SetActive(false);
            _mobileJumpButton.SetActive(false);
            _mobileLightAttackButton.SetActive(false);
            _mobileSpecialAttackButton.SetActive(false);
             _mobileJoystick.SetActive(false);
        }
#endif

#if UNITY_EDITOR || UNITY_ANDROID || UNITY_IOS
        private void FixMobileMenuButtonRectTransform()
        {
            var parentRectTransform = _menuButton.gameObject.transform.parent.gameObject.GetComponent<RectTransform>();
            if (parentRectTransform != null)
            {
                //Debug.Log(parentRectTransform.gameObject.name);
                parentRectTransform.anchorMin = new Vector2(0.5f, 0);
                parentRectTransform.anchorMax = new Vector2(0.5f, 0);
                parentRectTransform.anchoredPosition = new Vector3(-64.11499f, 28, 0);
                //Debug.Log(parentRectTransform.sizeDelta);
                parentRectTransform.sizeDelta = new Vector2(128.23f, 125.38f);
                //Debug.Log(parentRectTransform.sizeDelta);
            }
        }
#endif

        private void UpdateDurationTimer(float value)
        {
            _gameDurationTimer.UpdateTimer(value,false);
        }

        private void UpdateStartTimer(float value)
        {
            _gameStartTimer.UpdateTimer(value,true);

            if(previousGameStartTimer != (int)value)
            {
                if (_gameStartTimerSounds[(int)value] != null)
                {
                    AudioManager.Play(_gameStartTimerSounds[(int)value]);
                }
                previousGameStartTimer = (int)value;
            }

            if (!(value < 0) || ViewModel.GamePrepareTimerExpired.Value)
            {
                return;
            }

            _gameStartTimer.gameObject.SetActive(false);
            _brawlText.SetState(true);
        }
    }
}