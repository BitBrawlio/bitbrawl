using GameUI.Base;
using GameUI.ViewModels.Popups;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;

namespace GameUI.Views.Popups
{
    public class
        RematchPopupView : PopupView<RematchPopupViewModel>
    {
        [SerializeField]
        private Button _confirmButton;

        [SerializeField]
        private Button _cancelButton;

        [SerializeField]
        private Button _cancelXButton;

        [SerializeField] 
        private SoundClipAsset _uiClickSound;


        protected override void OnBind(CompositeDisposable disposables)
        {
            ViewModel.RematchCommand.CanExecute.SubscribeToInteractable(_confirmButton).AddTo(disposables);
            ViewModel.RematchCanceledCommand.CanExecute.SubscribeToInteractable(_cancelButton).AddTo(disposables);
            ViewModel.RematchCanceledCommand.CanExecute.SubscribeToInteractable(_cancelXButton).AddTo(disposables);
            ViewModel.ShowRematchPopup.WhereFalse().Subscribe(_ => ViewModel.PopupsFactory.ClosePopup(this))
                .AddTo(disposables);

            _confirmButton.OnClickAsObservable().Subscribe(_ =>
            {
                AudioManager.Play(_uiClickSound);
                ViewModel.RematchCommand.Execute();
                
            }).AddTo(disposables);
            
            _cancelButton.OnClickAsObservable().Subscribe(_ =>
            {
                AudioManager.Play(_uiClickSound);
                ViewModel.RematchCanceledCommand.Execute();
                ViewModel.PopupsFactory.ClosePopup(this);
            }).AddTo(disposables);

            _cancelXButton.OnClickAsObservable().Subscribe(_ =>
            {
                AudioManager.Play(_uiClickSound);
                ViewModel.RematchCanceledCommand.Execute();
                ViewModel.PopupsFactory.ClosePopup(this);
            }).AddTo(disposables);
        }
    }
}