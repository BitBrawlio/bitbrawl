using GameUI.Base;
using GameUI.EssentialComponents;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;

namespace GameUI.Views.Components
{
    public class GameModeButtonView : MonoView<AsyncReactiveCommand<int>>
    {
        [SerializeField]
        private Button _button;

        /*[SerializeField]
        private VisibleToggleState _normalBlock;

        [SerializeField]
        private VisibleToggleState _loadingBlock;

        [SerializeField]
        private ButtonHoverToggleBehaviour _toggle;*/

        [SerializeField]
        private SoundClipAsset _backButtonSound;

        [SerializeField]
        private int _buttonValue;

        protected override void OnBind(CompositeDisposable disposables)
        {
            var isLoadingObservable = ViewModel.CanExecute.Invert();

            ViewModel.CanExecute.SubscribeToInteractable(_button).AddTo(disposables);

            //isLoadingObservable.Subscribe(_loadingBlock.SetState).AddTo(disposables);
           /* isLoadingObservable.Subscribe(_toggle.SetForceHover).AddTo(disposables);
            ViewModel.CanExecute.Subscribe(_normalBlock.SetState).AddTo(disposables);*/

            _button.onClick.AddListener((() => ViewModel.Execute(_buttonValue)));
            _button.onClick.AddListener((() => AudioManager.Play(_backButtonSound)));
        }
    }
}
