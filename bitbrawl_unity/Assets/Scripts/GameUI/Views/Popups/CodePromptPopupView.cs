using GameUI.Base;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;

namespace GameUI.Views.Popups
{
    public class CodePromptPopupView : PopupView<(AsyncReactiveCommand<string> JoinCommand, PopupsFactory PopupFactory)>
    {
        [SerializeField]
        private TMP_InputField _inputField;

        [SerializeField]
        private Button _submitButton;

        [SerializeField]
        private Button _closeButton;

        [SerializeField]
        private Button _closeButtonCross;

        protected override void OnBind(CompositeDisposable disposables)
        {
            var isLoadingObservable = ViewModel.JoinCommand.CanExecute.Invert();

            _closeButton.OnClickAsObservable()
                .Subscribe(_ => ViewModel.PopupFactory.ClosePopup(this))
                .AddTo(disposables);

            if(_closeButtonCross != null)
            {
                _closeButtonCross.OnClickAsObservable()
                .Subscribe(_ => ViewModel.PopupFactory.ClosePopup(this))
                .AddTo(disposables);
            }
            

            _submitButton.OnClickAsObservable().Subscribe(_ =>
            {
                if(_inputField.text.Length != 0)
                {
                    ViewModel.JoinCommand.Execute(_inputField.text);
                    ViewModel.PopupFactory.ClosePopup(this);
                }
            }).AddTo(disposables);
        }

        private void Update()
        {
            #if !UNITY_EDITOR && UNITY_WEBGL
            if (Input.GetKeyDown(KeyCode.V) &&
                (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)))
            {
                WebGLNative.Clipboard.GetPasteText(gameObject.name, "GetPastedText");
            }
            #endif
        }

        public void GetPastedText(string pasteValue)
        {
            _inputField.SetTextWithoutNotify(pasteValue);
        }
    }
}