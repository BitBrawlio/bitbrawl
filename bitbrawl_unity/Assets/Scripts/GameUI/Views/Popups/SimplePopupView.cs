using GameUI.Base;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace GameUI.Views.Popups
{
    public class SimplePopupView : PopupView<(string Text, string ButtontText, ReactiveCommand Command)>
    {
        [SerializeField]
        public TMP_Text _text;

        [SerializeField]
        public TMP_Text _buttonText;

        [SerializeField]
        public Button _confirmButton;

        [SerializeField] private SoundClipAsset _buttonClickSound;
        
        protected override void OnBind(CompositeDisposable disposables)
        {
            ViewModel.Command.CanExecute.SubscribeToInteractable(_confirmButton).AddTo(disposables);

            _buttonText.text = ViewModel.ButtontText;
            _text.text = ViewModel.Text;

            _confirmButton.OnClickAsObservable().Subscribe(_ =>
            {
                AudioManager.Play(_buttonClickSound);
                ViewModel.Command.Execute();
            }).AddTo(disposables);
        }

    }
}