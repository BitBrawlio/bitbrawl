using GameUI.Base;
using GameUI.EssentialComponents;
using GameUI.Views.Popups;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;

namespace GameUI.Views.Components
{
    public class JoinRoomButtonView : MonoView<(AsyncReactiveCommand<string> JoinCommand, PopupsFactory PopupFactory)>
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
        private SoundClipAsset _buttonSound;
        
        protected override void OnBind(CompositeDisposable disposables)
        {
            var isLoadingObservable = ViewModel.JoinCommand.CanExecute.Invert();

            ViewModel.JoinCommand.CanExecute.SubscribeToInteractable(_button).AddTo(disposables);

            //isLoadingObservable.Subscribe(_loadingBlock.SetState).AddTo(disposables);
            isLoadingObservable.Subscribe(_toggle.SetForceHover).AddTo(disposables);
            ViewModel.JoinCommand.CanExecute.Subscribe(_normalBlock.SetState).AddTo(disposables);

            _button
                .OnClickAsObservable()
                .Subscribe(_ =>
                {
                    ViewModel.PopupFactory
                        .OpenPopup<CodePromptPopupView, (AsyncReactiveCommand<string> JoinCommand, PopupsFactory
                            PopupFactory)>((ViewModel.JoinCommand, ViewModel.PopupFactory))
                        .AddTo(disposables);
                    AudioManager.Play(_buttonSound);
                })
                .AddTo(disposables);
        }
    }
}