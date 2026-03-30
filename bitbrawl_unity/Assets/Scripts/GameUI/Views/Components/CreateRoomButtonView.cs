using GameUI.Base;
using GameUI.EssentialComponents;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;

namespace GameUI.Views.Components
{
    public class CreateRoomButtonView : MonoView<ReactiveCommand>
    {
        [SerializeField]
        private Button _button;

        [SerializeField]
        private VisibleToggleState _normalBlock;

        [SerializeField]
        private VisibleToggleState _loadingBlock;

        [SerializeField]
        private ButtonHoverToggleBehaviour _toggle;

        [SerializeField] 
        private SoundClipAsset _backButtonSound;
        
        protected override void OnBind(CompositeDisposable disposables)
        {
            var isLoadingObservable = ViewModel.CanExecute.Invert();

            ViewModel.CanExecute.SubscribeToInteractable(_button).AddTo(disposables);

            //isLoadingObservable.Subscribe(_loadingBlock.SetState).AddTo(disposables);
            isLoadingObservable.Subscribe(_toggle.SetForceHover).AddTo(disposables);
            ViewModel.CanExecute.Subscribe(_normalBlock.SetState).AddTo(disposables);

            ViewModel.BindTo(_button).AddTo(disposables);
            _button.onClick.AddListener((() => AudioManager.Play(_backButtonSound)));
        }
    }
}