using GameUI.Base;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;
using WebGLNative;

namespace GameUI.Views.Components
{
    public class GeneralStringBlockView : MonoView<IReadOnlyReactiveProperty<string>>
    {
        [SerializeField]
        private VisibleToggleState _visibleState;

        [SerializeField]
        private TMP_Text _textLabel;

        protected override void OnBind(CompositeDisposable disposables)
        {
            void SetCode(string text)
            {
                if (string.IsNullOrEmpty(text))
                {
                    return;
                }

                _textLabel.SetText(text);
            }

            ViewModel
                .Subscribe(SetCode)
                .AddTo(disposables);

            ViewModel
                .Select(string.IsNullOrEmpty)
                .Invert()
                .Subscribe(_visibleState.SetState)
                .AddTo(disposables);
        }
    }
}