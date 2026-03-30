using GameUI.Base;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace GameUI.Views.Popups
{
    public class ConfirmPopupView : PopupView<(string Text, AsyncReactiveCommand Command, PopupsFactory PopupsFactory)>
    {
        [SerializeField]
        private TMP_Text _text;

        [SerializeField]
        private Button _confirmButton;

        [SerializeField]
        private Button _cancelButton;

        [SerializeField] 
        private SoundClipAsset _uiClickSound;

        protected override void OnBind(CompositeDisposable disposables)
        {
            ViewModel.Command.CanExecute.SubscribeToInteractable(_confirmButton).AddTo(disposables);
            ViewModel.Command.CanExecute.SubscribeToInteractable(_cancelButton).AddTo(disposables);

            _text.text = ViewModel.Text;

            _confirmButton.OnClickAsObservable().Subscribe(_ => 
            {
                AudioManager.Play(_uiClickSound);
                ViewModel.Command.Execute();
            }).AddTo(disposables);
            
            _cancelButton.OnClickAsObservable().Subscribe(_ => 
            {
                AudioManager.Play(_uiClickSound);
                ViewModel.PopupsFactory.ClosePopup(this);
            }).AddTo(disposables);
        }
    }
}