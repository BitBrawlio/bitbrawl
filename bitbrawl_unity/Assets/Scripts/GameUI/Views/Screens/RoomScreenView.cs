using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameUI.Base;
using GameUI.Base.Extension;
using GameUI.ViewModels.Components;
using GameUI.ViewModels.Screens;
using GameUI.Views.Components;
using GameUI.Views.Popups;
using Quantum;
using UniRx;
using UnityEngine;
using Utilities.Extensions;
using Button = UnityEngine.UI.Button;
using TMPro;
using ModestTree;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace GameUI.Views.Screens
{
    public class RoomScreenView : MonoView<RoomScreenViewModel>
    {
        [SerializeField]
        public Button _backButton;

        [SerializeField]
        private CanvasGroup _roomRootCanvasGroup;

        [SerializeField]
        private CodeBlockView _codeBlockView;

        [SerializeField]
        private GeneralStringBlockView _gameModeBlockView;

        [SerializeField]
        private SpectatorCountView _spectatorCountView;

        [SerializeField]
        private Transform versusSprite;

        [SerializeField]
        private List<RoomPlayerBlockView> _playersBlockView;

        [SerializeField]
        private CharactersPickerView _charactersPickerView;

        [SerializeField]
        private RoomReadyBlockView _roomReadyBlockView;

        [SerializeField]
        private RoomEveryoneReadyBlockView _everyoneReadyBlockView;

        [SerializeField] 
        private SoundClipAsset _uiClickSound;

        [SerializeField] private SoundClipAsset _characterSelectScreenMusic;

        [SerializeField]
        private SoundClipAsset _ambientMenuMusic;
        [SerializeField]
        private SoundClipAsset _randomMapNextSFX;
        [SerializeField]
        private SoundClipAsset _randomMapSelectedSFX;

        [SerializeField]
        private List<ChoosenMapPair> MapsToBeRandomed;

        [SerializeField]
        private GameObject MapLoadingGameobject;
        
        [SerializeField]
        private GameObject MapRandomizeGameobject;

        [SerializeField]
        private List<GameUI.EssentialComponents.ToggleBehavior> mapToggleList;

        [SerializeField]
        private TextMeshProUGUI MapLoadingMapNameText;
        
        private CompositeDisposable _disposables;
        private IDisposable _curControlsPopup;
        
        [HideInInspector]
        public Quantum.GameModeData gameMode;
        [HideInInspector]
        public Quantum.CharactersContainer charactersContainer;

        int expectedPlayerCount;
        private Coroutine mapCoroutine;

        [Serializable]
        class ChoosenMapPair
        {
            public string MapName;
            public GameObject MapLoadingGameObject;
            public SoundClipAsset SoundClip;
        }
        protected override void OnBind(CompositeDisposable disposables)
        {
            OnEnterRoomScreenView();
            _disposables = disposables;

            ViewModel.CanPickCharacters.Subscribe(_roomRootCanvasGroup.SetInteractable).AddTo(disposables);

            gameMode = UnityDB.FindAsset<GameModeContainerAsset>("Resources/DB/Levels/GameModeAsset").Settings.GameMode[ViewModel.GetGameMode()];
            expectedPlayerCount = gameMode.teamCount * gameMode.teamMemberCount;
            charactersContainer = UnityDB.FindAsset<CharactersContainerAsset>("Resources/DB/Characters/CharactersContainer").Settings;
            for (var i = 0; i < expectedPlayerCount; i++)
            {
                _playersBlockView[i].screenView = this;
                _playersBlockView[i].MoveButton.OnClickAsObservable().SubscribeWithState(_playersBlockView[i], (_, blockView) => blockView.ChangePosButton(_charactersPickerView)).AddTo(disposables);
                _playersBlockView[i].AddBotButton.OnClickAsObservable().SubscribeWithState(_playersBlockView[i], (_, blockView) => blockView.AddBotButtonClick(_charactersPickerView, expectedPlayerCount)).AddTo(disposables);
                _playersBlockView[i].RemoveBotButton.OnClickAsObservable().SubscribeWithState(_playersBlockView[i], (_, blockView) => blockView.RemoveBotButtonClick(_charactersPickerView)).AddTo(disposables);
                _playersBlockView[i].gameObject.SetActive(true);
                _playersBlockView[i].IsMasterClient = ViewModel.IsMasterClient;
                _playersBlockView[i].IsMatchmaking = ViewModel.IsMatchmaking;
                _playersBlockView[i].UpdateButton();

                foreach (var player in ViewModel.Players)
                {
                    if (player.Key == i)
                    {
                        var view = _playersBlockView[player.Key];
                        view.BindViewModel((player.Value, ViewModel.Characters.ToList())).AddTo(_disposables);
                        break;
                    }
                }
            }
            for (var i = expectedPlayerCount; i < _playersBlockView.Count; i++)
            {
                _playersBlockView[i].gameObject.SetActive(false);
                _playersBlockView[i].transform.SetAsLastSibling();
            }

            ViewModel.Players.ObserveAdd().Subscribe(OnPlayerAdded).AddTo(disposables);
            ViewModel.LeaveRoomCommand.BindTo(_backButton).AddTo(disposables);
            ViewModel.AllPlayersReady.Invert().Subscribe(OnAllPlayersReadyChanged).AddTo(disposables);

            _roomReadyBlockView.BindViewModel(ViewModel).AddTo(disposables);
            _charactersPickerView.BindViewModel(ViewModel).AddTo(disposables);
            _codeBlockView.BindViewModel(ViewModel.RoomJoinCode).AddTo(disposables);
            _gameModeBlockView.BindViewModel(new ReactiveProperty<string>(gameMode.name));
            _everyoneReadyBlockView.BindViewModel(ViewModel).AddTo(disposables);

            _spectatorCountView.BindViewModel(ViewModel.SpectatorsCount).AddTo(disposables);

            /*_controlsButton.OnClickAsObservable().Subscribe((_ =>
            {
                AudioManager.Play(_uiClickSound);
                ViewModel.PopupsFactory.OpenPopup<ControlsInfoPopupView, PopupsFactory>(ViewModel.PopupsFactory)
                    .AddTo(disposables);
            })).AddTo(disposables);*/

            ViewModel.PlayerLeftGameTrigger.WhenTrue().Subscribe(_ =>
            {
                _curControlsPopup = ViewModel.PopupsFactory
                    .OpenPopup<SimplePopupView, (string Text, string ButtontText, ReactiveCommand Command)>(
                        ("The opponent left room", "Main menu", ViewModel.LeaveRoomCommand));
            }).AddTo(disposables);

            ViewModel.PlayerUnableJoinQueueTrigger.WhenTrue().Subscribe(_ =>
            {
                _curControlsPopup = ViewModel.PopupsFactory
                    .OpenPopup<SimplePopupView, (string Text, string ButtontText, ReactiveCommand Command)>(
                        ("The opponent unable to join room", "Main menu", ViewModel.LeaveRoomCommand));
            }).AddTo(disposables);

            ViewModel.CharacterSelectTimerTrigger.WhenTrue().Subscribe(_ =>
            {
                _curControlsPopup = ViewModel.PopupsFactory
                    .OpenPopup<SimplePopupView, (string Text, string ButtontText, ReactiveCommand Command)>(
                        ("Tournament have expired", "Main menu", ViewModel.LeaveRoomCommand));
            }).AddTo(disposables);

            _backButton.onClick.AddListener((() =>
            {
                AudioManager.Play(_uiClickSound);
            }) );

            /*
            ViewModel.WaitingForPlayer.Subscribe(value =>
            {
                Debug.Log("WaitingForPlayer" + ViewModel.Players.Count + "expected" + expectedPlayerCount);
                if (value)
                {
                    ViewModel.PopupsFactory.OpenPopup<ConnectionPopupView, string>("Waiting for other player");
                }
                else
                {
                    ViewModel.PopupsFactory.ClosePopup<ConnectionPopupView>();
                }
            }).AddTo(disposables);
            */
            
            ViewModel.WaitingForPlayer.Value = ViewModel.Players.Count != expectedPlayerCount;
            
            QuantumEvent.Subscribe<EventMapChanged>(this, OnMapChanged);
            _backButton.gameObject.SetActive(!ViewModel.IsInTournament());
        }

        private void OnMapChanged(EventMapChanged callback)
        {
            MapLoadingGameobject.SetActive(false);
            foreach (var randomMap in MapsToBeRandomed)
            {
                randomMap.MapLoadingGameObject.SetActive(false);
            }

            AudioManager.StopAll();

            if (mapCoroutine == null)
                mapCoroutine = StartCoroutine(PlayRandomMap(callback.LevelIndex));
        }

        IEnumerator PlayRandomMap(int choosenIndex)
        {
            MapRandomizeGameobject.SetActive(true);
            float stayTime = 0.1f;
            float timePass = 0;
            int currentHighlighted = 0;
            while (timePass < 1)
            {
                mapToggleList[currentHighlighted].SetActive(true);
                yield return new WaitForSeconds(stayTime);
                timePass += stayTime;
                mapToggleList[currentHighlighted].SetActive(false) ;
                currentHighlighted++;
                AudioManager.Play(_randomMapNextSFX);
                if (currentHighlighted >= mapToggleList.Count) currentHighlighted = 0;
            }
            while (currentHighlighted != choosenIndex)
            {
                mapToggleList[currentHighlighted].SetActive(true);
                yield return new WaitForSeconds(stayTime);
                timePass += stayTime;
                mapToggleList[currentHighlighted].SetActive(false);
                currentHighlighted++;
                AudioManager.Play(_randomMapNextSFX);
                if (currentHighlighted >= mapToggleList.Count) currentHighlighted = 0;
            }
            AudioManager.Play(_randomMapSelectedSFX);
            mapToggleList[currentHighlighted].SetActive(true);
            mapCoroutine = null;
            if (MapsToBeRandomed[choosenIndex] != null)
            {
                AudioManager.Play(MapsToBeRandomed[choosenIndex].SoundClip);
            }
            ShowMapLoading(choosenIndex).Forget();
        }

        private async UniTask ShowMapLoading(int choosenIndex)
        {
            await UniTask.Delay(1000);
            MapLoadingGameobject.SetActive(true);

            foreach(var randomMap in MapsToBeRandomed)
            {
                randomMap.MapLoadingGameObject.SetActive(false);
            }

            if (MapsToBeRandomed[choosenIndex] != null)
            {
                MapLoadingMapNameText.text = MapsToBeRandomed[choosenIndex].MapName;
                MapsToBeRandomed[choosenIndex].MapLoadingGameObject.SetActive(true);
            }
        }

        private void OnAllPlayersReadyChanged(bool value)
        {
            _curControlsPopup?.Dispose();
            _backButton.gameObject.SetActive(value);
            _roomReadyBlockView.gameObject.SetActive(value);
            _roomRootCanvasGroup.gameObject.SetActive(value);
        }

        private void OnPlayerAdded(DictionaryAddEvent<PlayerRef, RoomPlayerViewModel> addEvent)
        {
            var view = _playersBlockView[addEvent.Key];
            view.gameObject.SetActive(true);
            view.gameObject.GetComponent<RoomPlayerBlockView>().SetCharName(addEvent.Value.Name.Value);
            view.BindViewModel((addEvent.Value, ViewModel.Characters.ToList())).AddTo(_disposables);
            ViewModel.WaitingForPlayer.Value = !(ViewModel.Players.Count == expectedPlayerCount);
        }

        public void UpdateBlockSiblingIndex()
        {
            versusSprite.SetAsLastSibling();
            for (var k = 0; k < expectedPlayerCount; k++)
            {
                for (var i = 0; i < expectedPlayerCount; i++)
                {
                    for (var j = 0; j < _playersBlockView.Count; j++)
                    {
                        if (_playersBlockView[j].GetSiblingIndex() == i)
                        {
                            _playersBlockView[j].UpdateSiblingIndex();
                            break;
                        }
                    }
                }
            }
            versusSprite.SetSiblingIndex(expectedPlayerCount / 2);
           
        }

        void OnEnterRoomScreenView()
        {
            if (!AudioManager.IsAudioPlaying(_characterSelectScreenMusic))
            {
                AudioManager.StopAll();
                AudioManager.Play(_characterSelectScreenMusic);
            }

        }

        public int GetBlockViewIndex(Transform blockViewTransform)
        {
            versusSprite.SetAsLastSibling();
            int index = blockViewTransform.GetSiblingIndex();
            versusSprite.SetSiblingIndex(expectedPlayerCount / 2);
            //Debug.Log("GetBlockViewIndex " + blockViewTransform.name + " " + index);
            return index;
        }
    }
}