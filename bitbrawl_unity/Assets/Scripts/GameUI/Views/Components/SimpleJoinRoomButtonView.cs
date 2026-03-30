using GameUI.Base;
using GameUI.EssentialComponents;
using GameUI.Views.Popups;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;

namespace GameUI.Views.Components
{
    public class SimpleJoinRoomButtonView : MonoView<(AsyncReactiveCommand<string> JoinCommand, PopupsFactory PopupFactory)>
    {
        [SerializeField]
        private Button _button;

        [SerializeField]
        private SoundClipAsset _buttonSound;

        protected override void OnBind(CompositeDisposable disposables)
        {
            var isLoadingObservable = ViewModel.JoinCommand.CanExecute.Invert();

            ViewModel.JoinCommand.CanExecute.SubscribeToInteractable(_button).AddTo(disposables);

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