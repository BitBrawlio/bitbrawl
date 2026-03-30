using GameUI.Base;
using GameUI.EssentialComponents;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;

namespace GameUI.Views.Components
{
    public class SimpleCreateRoomButtonView : MonoView<ReactiveCommand>
    {
        [SerializeField]
        private Button _button;

        [SerializeField]
        private SoundClipAsset _backButtonSound;

        protected override void OnBind(CompositeDisposable disposables)
        {
            var isLoadingObservable = ViewModel.CanExecute.Invert();

            ViewModel.CanExecute.SubscribeToInteractable(_button).AddTo(disposables);

            ViewModel.BindTo(_button).AddTo(disposables);
            _button.onClick.AddListener((() => AudioManager.Play(_backButtonSound)));
        }
    }
}