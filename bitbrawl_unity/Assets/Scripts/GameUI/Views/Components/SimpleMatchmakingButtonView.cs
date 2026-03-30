using GameUI.Base;
using GameUI.EssentialComponents;
using GameUI.ViewModels.Components;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;

namespace GameUI.Views.Components
{
    public class SimpleMatchmakingButtonView : MonoView<MultipleModeMatchmakingViewModel>
    {
        [SerializeField]
        private Button _startMatchmakingButton;

        [SerializeField]
        private SoundClipAsset _buttonClickSound;

        public GameModeOptionButtonView buttonParent;
        public int gameModeValue;

        protected override void OnBind(CompositeDisposable disposables)
        {
            var isLoadingObservable = ViewModel.JoinQueueCommand.CanExecute.Invert().Merge
            (ViewModel.LeaveQueueCommand.CanExecute.Invert()
            );

            var isNormalObservable = ViewModel.InQueue.CombineLatest
            (isLoadingObservable,
                (isMatchmaking, isLoading) => !isMatchmaking && !isLoading
            );

            _startMatchmakingButton.onClick.AddListener((() => AudioManager.Play(_buttonClickSound)));
            buttonParent.stopMatchmakingButton.onClick.AddListener((() => AudioManager.Play(_buttonClickSound)));

            ViewModel.GameMode.Value = gameModeValue;
            ViewModel.localMatchmaker.PublicRoomMatchmaker.Value.InMatchmakingQueue.Subscribe(isQueue =>
              UpdateQueue(isQueue, disposables)
            ).AddTo(disposables);

            //Debug.Log("Jyo " + gameModeValue);
            ReactiveCommand MatchmakingCommand = new();
            MatchmakingCommand.Subscribe(_ =>
               ViewModel.JoinQueueCommand.Execute(gameModeValue)
            ).AddTo(disposables);
            MatchmakingCommand.BindTo(_startMatchmakingButton).AddTo(disposables);
            //ViewModel.JoinQueueCommand.BindTo(_startMatchmakingButton).AddTo(disposables);
            ViewModel.LeaveQueueCommand.BindTo(buttonParent.stopMatchmakingButton).AddTo(disposables);


            // // bind routine block
            ViewModel.InQueue
                .Subscribe(SetRoutineBlock)
                .AddTo(disposables);

            ViewModel.InQueue.WhenTrue().Subscribe(_ => buttonParent.dullTimer.BindViewModel(null).AddTo(disposables))
                .AddTo(disposables);

            // bind normal block
            /*isNormalObservable
                .Subscribe(_normalBlock.SetState)
                .AddTo(disposables);*/

            //bind scale selection state
            /*isNormalObservable.Select(isNormal => !isNormal)
                .Subscribe(_toggle.SetForceHover)
                .AddTo(disposables);*/

            buttonParent.dullTimer.multipleMatchmakingModel = ViewModel;
        }

        void UpdateQueue(bool isQueue, CompositeDisposable disposables)
        {
            if (ViewModel.localMatchmaker.PublicRoomMatchmaker.Value.MatchmakingQueueGameMode.Value == gameModeValue && isQueue)
            {
                //Debug.Log("jyo UpdateQueue" + gameModeValue);
                buttonParent.dullTimer.BindViewModel(null).AddTo(disposables);
            }
        }

        void SetRoutineBlock(bool isToggled)
        {
            buttonParent.routineBlock.SetState(isToggled && buttonParent.IsToggleOption());
            buttonParent.ToggleOptionBlock(false);
            buttonParent.ToggleNormalBlock(!isToggled);
        }
    }
}