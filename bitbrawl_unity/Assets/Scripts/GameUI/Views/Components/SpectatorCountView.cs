using GameUI.Base;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Utilities.Extensions;
using WebGLNative;

namespace GameUI.Views.Components
{
    public class SpectatorCountView : MonoView<ReactiveProperty<int>>
    {
        [SerializeField]
        private VisibleToggleState _visibleState;

        [SerializeField]
        private TMP_Text spectatorCount;

        protected override void OnBind(CompositeDisposable disposables)
        {
            void SetCode(int count)
            {
                spectatorCount.SetText(count.ToString());
            }

            bool NotZero(int value)
            {
                return value > 0;
            }

            ViewModel
               .Subscribe(SetCode)
               .AddTo(disposables);

            ViewModel
                .Select(NotZero)
                .Invert()
                .Subscribe(_visibleState.SetState)
                .AddTo(disposables);
        }

        private void Awake()
        {
            _visibleState.SetState(false);
        }
    }
}
