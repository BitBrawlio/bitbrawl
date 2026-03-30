using GameUI.Base;
using GameUI.EssentialComponents;
using GameUI.ViewModels.Components;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;

namespace GameUI.Views.Components
{
    public class MatchmakingButtonView : MonoView<MatchmakingViewModel>
    {
        [SerializeField]
        private Button _startMatchmakingButton;

        [SerializeField]
        private Button _stopMatchmakingButton;

        [SerializeField]
        private ButtonHoverToggleBehaviour _toggle;

        [SerializeField]
        private DullTimer _dullTimer;

        [SerializeField]
        private VisibleToggleState _normalBlock;

        [SerializeField]
        private VisibleToggleState _routineBlock;

        [SerializeField] 
        private SoundClipAsset _buttonClickSound;
        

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
            _stopMatchmakingButton.onClick.AddListener((() => AudioManager.Play(_buttonClickSound)));
            
            ViewModel.JoinQueueCommand.BindTo(_startMatchmakingButton).AddTo(disposables);
            ViewModel.LeaveQueueCommand.BindTo(_stopMatchmakingButton).AddTo(disposables);
            

            // // bind routine block
            ViewModel.InQueue
                .Subscribe(_routineBlock.SetState)
                .AddTo(disposables);
            
            ViewModel.InQueue.WhenTrue().Subscribe(_ => _dullTimer.BindViewModel(null).AddTo(disposables))
                .AddTo(disposables);

            // bind normal block
            isNormalObservable
                .Subscribe(_normalBlock.SetState)
                .AddTo(disposables);

            //bind scale selection state
            isNormalObservable.Select(isNormal => !isNormal)
                .Subscribe(_toggle.SetForceHover)
                .AddTo(disposables);

            _dullTimer.matchmakingModel = ViewModel;
        }
    }
}