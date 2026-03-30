using GameUI.Base;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace GameUI.Views.Popups
{
    public class ControlsInfoPopupView : PopupView<PopupsFactory>
    {
        [SerializeField]
        private Button _backButton;

        [SerializeField]
        private Toggle _keyboardToggle;

        [SerializeField]
        private Toggle _gamepadToggle;

        [SerializeField]
        private VisibleToggleState _gamepadBlock;

        [SerializeField]
        private VisibleToggleState _keyboardBlock;

        [SerializeField] 
        private SoundClipAsset _backButtonSound;
        
        protected override void OnBind(CompositeDisposable disposables)
        {
            _backButton.OnClickAsObservable()
                .Subscribe(_ =>
                    {
                        AudioManager.Play(_backButtonSound );
                        ViewModel.ClosePopup(this);
                    })
                    .AddTo(disposables);

            _keyboardToggle.OnValueChangedAsObservable()
                .StartWith(_keyboardToggle.isOn)
                .Subscribe(_keyboardBlock.SetState)
                .AddTo(disposables);

            _gamepadToggle.OnValueChangedAsObservable()
                .StartWith(_gamepadToggle.isOn)
                .Subscribe(_gamepadBlock.SetState)
                .AddTo(disposables);
        }
    }
}