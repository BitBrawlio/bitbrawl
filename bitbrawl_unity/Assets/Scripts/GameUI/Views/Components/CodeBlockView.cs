// using Codeavr.UnityExtensions;

using GameUI.Base;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;
using WebGLNative;

namespace GameUI.Views.Components
{
    public class CodeBlockView : MonoView<IReadOnlyReactiveProperty<string>>
    {
        [SerializeField]
        private VisibleToggleState _visibleState;

        [SerializeField]
        private TMP_Text _codeLabel;

        [SerializeField] 
        private Button _copyButton;

        protected override void OnBind(CompositeDisposable disposables)
        {
            void SetCode(string text)
            {
                if (string.IsNullOrEmpty(text))
                {
                    return;
                }

                _codeLabel.SetText(text);
            }

            _copyButton.OnClickAsObservable().Subscribe(OnCopyButtonClicked).AddTo(disposables);

            ViewModel
                .Subscribe(SetCode)
                .AddTo(disposables);

            ViewModel
                .Select(string.IsNullOrEmpty)
                .Invert()
                .Subscribe(_visibleState.SetState)
                .AddTo(disposables);
        }

        private void OnCopyButtonClicked(Unit obj)
        {
            Clipboard.SetText(_codeLabel.text);
        }
    }
}