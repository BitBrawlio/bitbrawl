using GameUI.Base;
using GameUI.EssentialComponents;
using GameUI.Views.Screens;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;

namespace GameUI.Views.Components
{
    public class GameModeOptionButtonView : MonoView<ReactiveCommand>
    {
        [SerializeField]
        public Button stopMatchmakingButton;

        public Button normalButton;
        [SerializeField]
        private VisibleToggleState _normalBlock;

        [SerializeField]
        private VisibleToggleState _lockBlock;

        [SerializeField]
        private VisibleToggleState _loadingBlock;

        [SerializeField]
        private VisibleToggleState _optionBlock;

        public VisibleToggleState routineBlock;
        public DullTimer dullTimer;

        public SimpleCreateRoomButtonView createRoomButton;
        public SimpleJoinRoomButtonView joinRoomButton;
        public SimpleMatchmakingButtonView queueButton;

        [SerializeField]
        private ButtonHoverToggleBehaviour _toggle;

        [SerializeField]
        private SoundClipAsset _backButtonSound;

        public int _gameModeValue;
        public bool isLock;
        bool temporaryLock = false;

        protected override void OnBind(CompositeDisposable disposables)
        {
            var isLoadingObservable = ViewModel.CanExecute.Invert();

            ViewModel.CanExecute.SubscribeToInteractable(normalButton).AddTo(disposables);

            //isLoadingObservable.Subscribe(_loadingBlock.SetState).AddTo(disposables);
            isLoadingObservable.Subscribe(_toggle.SetForceHover).AddTo(disposables);
            ViewModel.CanExecute.Subscribe(_normalBlock.SetState).AddTo(disposables);

            ViewModel.BindTo(normalButton).AddTo(disposables);
            normalButton.onClick.AddListener((() => AudioManager.Play(_backButtonSound)));
            normalButton.onClick.AddListener((() => Debug.Log("ButtonClick")));
            normalButton.onClick.AddListener((() => FindObjectOfType<CasualPlayScreenView>().SetRoomMode(_gameModeValue)));

            queueButton.buttonParent = this;
            _lockBlock.SetState(isLock);
        }

        public void ToggleOptionBlock()
        {
            _optionBlock.SetState(!_optionBlock.IsToggled);
        }

        public void ToggleOptionBlock(bool toggle)
        {
            _optionBlock.SetState(toggle);
        }

        public bool IsToggleOption()
        {
            return _optionBlock.IsToggled;
        }

        public void ToggleNormalBlock(bool toggle)
        {
            if (toggle)
            {
                _normalBlock.SetState(ViewModel.CanExecute.Value);
            }
            else
            {
                _normalBlock.SetState(toggle);
            }
        }

        public bool IsMatchRoutine()
        {
            return routineBlock.IsToggled;
        }

        public void TempLockButton(bool tempLock)
        {
            temporaryLock = tempLock;
            _lockBlock.SetState(isLock || temporaryLock);
        }
    }
}