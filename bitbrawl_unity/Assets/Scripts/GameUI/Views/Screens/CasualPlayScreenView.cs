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
    public class CasualPlayScreenView : MonoView<CasualPlayScreenViewModel>
    {
        [SerializeField]
        private GameModeOptionButtonView[] gameModeButtonView;

        [SerializeField]
        private CanvasGroup _buttonCanvasGroup;

        [SerializeField]
        private Button _backButton;

        [SerializeField]
        private SoundClipAsset _backButtonSound;

        //public Quantum.AssetRefGameModeContainer GameModeContainer;

        protected override void OnBind(CompositeDisposable disposables)
        {
            _backButton.onClick.AddListener((() => AudioManager.Play(_backButtonSound)));
            ViewModel.BackCommand.BindTo(_backButton).AddTo(disposables);

            //var gameMode = UnityDB.FindAsset<GameModeContainerAsset>(GameModeContainer.Id).Settings.GameMode; 

            for (var i = 0; i < gameModeButtonView.Length; i++)
            {
                GameModeOptionButtonView buttonView = gameModeButtonView[i];
                gameModeButtonView[i].GetComponent<CanvasGroup>().SetInteractable(true);

                //Check is game mode enabled or not.
                var gameMode = UnityDB.FindAsset<GameModeContainerAsset>("Resources/DB/Levels/GameModeAsset").Settings.GameMode[buttonView._gameModeValue];
                if(gameMode.isAvailable == false)
                {
                    buttonView.isLock = true;
                }

                int index = i;
                ReactiveCommand PickOptionCommand = new();
                PickOptionCommand.Subscribe(_ =>
                   PickOption(index)
                ).AddTo(disposables);
                buttonView.BindViewModel(PickOptionCommand).AddTo(disposables);

                ReactiveCommand CreateRoomCommand = new();
                CreateRoomCommand.Subscribe(_ =>
                {
                    PlayerPrefs.SetFloat("FindBOTMatch", 0);
                    ViewModel.PrivateGame.CreateCommand.Execute(buttonView._gameModeValue);
                }
                   
                ).AddTo(disposables);

                gameModeButtonView[i].createRoomButton.BindViewModel(CreateRoomCommand).AddTo(disposables);
                gameModeButtonView[i].joinRoomButton.BindViewModel((ViewModel.PrivateGame.JoinCommand, ViewModel.PopupsFactory)).AddTo(disposables);
                gameModeButtonView[i].queueButton.gameModeValue = buttonView._gameModeValue;
                gameModeButtonView[i].queueButton.BindViewModel(ViewModel.Matchmaking).AddTo(disposables);

                ViewModel.Matchmaking.InQueue.Subscribe(inQueue =>
                {
                    DisableOtherButton(inQueue);
                }).AddTo(disposables);
            }

            var somethingIsLoading = Observable.CombineLatest
            (
                ViewModel.PrivateGame.JoinCommand.CanExecute.Invert(),
                ViewModel.PrivateGame.CreateCommand.CanExecute.Invert(),
                ViewModel.Matchmaking.JoinQueueCommand.CanExecute.Invert(),
                ViewModel.Matchmaking.LeaveQueueCommand.CanExecute.Invert()
            ).Select(x => x.Any(y => y));

            somethingIsLoading.Invert().Subscribe(_buttonCanvasGroup.SetInteractable).AddTo(disposables);

            ViewModel.Spinner.WhenTrue()
                .Subscribe(
                    _ => ViewModel.PopupsFactory.OpenPopup<ConnectionPopupView, string>("Joining match..."))
                .AddTo(disposables);

            ViewModel.Spinner.WhereFalse().Subscribe(_ => ViewModel.PopupsFactory.ClosePopup<ConnectionPopupView>())
                .AddTo(disposables);
        }

        public void SetRoomMode(int mode)
        {
            ViewModel.PrivateGame.roomMode = mode;
            //Debug.Log("modeset " + mode);
        }
        public void PickOption(int index)
        {
            for (var i = 0; i < gameModeButtonView.Length; i++)
            {
                if (i == index)
                {
                    gameModeButtonView[i].ToggleOptionBlock();
                }
                else
                {
                    gameModeButtonView[i].ToggleOptionBlock(false);
                }
            }
        }

        public void DisableOtherButton(bool disable)
        {
            for (var i = 0; i < gameModeButtonView.Length; i++)
            {
                //if (!gameModeButtonView[i].IsMatchRoutine() && !gameModeButtonView[i].IsToggleOption())
                if (gameModeButtonView[i]._gameModeValue != ViewModel.Matchmaking.localMatchmaker.GameMode.Value)
                {
                    //Debug.Log("Jyo disable " + gameModeButtonView[i].name);
                    //gameModeButtonView[i].GetComponent<CanvasGroup>().SetInteractable(disable);
                    gameModeButtonView[i].TempLockButton(disable);
                }
            }
        }
    }
}